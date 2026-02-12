using AbraqNurseryUI.Constants;
using AbraqNurseryUI.Extensions;
using AbraqNurseryUI.Filters;
using AbraqNurseryUI.Models.Auth;
using AbraqNurseryUI.Models.Line;
using AbraqNurseryUI.Services.Line;
using AbraqNurseryUI.Services.Patch;
using AbraqNurseryUI.Services.Site;
using Microsoft.AspNetCore.Mvc;

namespace AbraqNurseryUI.Controllers
{
    [SessionCheck]
    public class LineController : Controller
    {
        private readonly ILineService _lineService;
        private readonly ISiteService _siteService;
        private readonly IPatchService _patchService;

        public LineController(ILineService lineService, ISiteService siteService, IPatchService patchService)
        {
            _lineService = lineService;
            _siteService = siteService;
            _patchService = patchService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? siteId, int? patchId, CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                // Load sites for dropdown
                var siteResponse = await _siteService.GetAllSitesAsync(session.Token, ct);
                ViewBag.Sites = siteResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();
                ViewBag.SelectedSiteId = siteId;
                ViewBag.SelectedPatchId = patchId;

                List<LineMaster> lines = new List<LineMaster>();

                if (patchId.HasValue)
                {
                    var response = await _lineService.GetAllLinesAsync(session.Token, patchId.Value, ct);
                    if (response?.IsSuccess == true)
                    {
                        lines = response.ResponseData ?? new List<LineMaster>();
                        
                        // Fetch patch details to get the PatchCode
                        var patchResponse = await _patchService.GetPatchByIdAsync(patchId.Value, session.Token, ct);
                        if (patchResponse?.IsSuccess == true && patchResponse.ResponseData != null)
                        {
                            foreach (var line in lines)
                            {
                                line.PatchCode = patchResponse.ResponseData.PatchCode;
                            }
                        }
                    }
                    else
                    {
                        ViewBag.Error = response?.Message ?? "Failed to load line list.";
                    }
                }
                
                return View(lines);
            }
            catch (Exception)
            {
                ViewBag.Error = "A connection error occurred. Please try again later.";
                return View(new List<LineMaster>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Add(int? siteId, int? patchId, CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var sitesResponse = await _siteService.GetAllSitesAsync(session.Token, ct);
            ViewBag.Sites = sitesResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();

            ViewBag.SelectedSiteId = siteId;

            return View(new LineRequest { PatchIdFK = patchId ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(LineRequest request, CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            if (!ModelState.IsValid)
            {
                var sitesResponse = await _siteService.GetAllSitesAsync(session.Token, ct);
                ViewBag.Sites = sitesResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();
                return View(request);
            }

            try
            {
                var response = await _lineService.AddLineAsync(request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    TempData["SuccessMessage"] = response.Message ?? "Line added successfully!";
                    // We need to find the siteId for this patch to redirect back correctly
                    var patchResponse = await _patchService.GetPatchByIdAsync(request.PatchIdFK, session.Token, ct);
                    int siteId = patchResponse?.ResponseData?.SiteIDFK ?? 0;
                    
                    return RedirectToAction(nameof(Add), new { siteId = siteId, patchId = request.PatchIdFK });
                }

                ModelState.AddModelError("", response?.Message ?? "Failed to add line. Please try again.");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            var sitesRestatResponse = await _siteService.GetAllSitesAsync(session.Token, ct);
            ViewBag.Sites = sitesRestatResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();
            return View(request);
        }

        [HttpGet]
        public async Task<JsonResult> GetPatchesBySite(int siteId, CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return Json(new { isSuccess = false, message = "Session expired" });
            }

            var response = await _patchService.GetAllPatchesAsync(session.Token, siteId, ct);
            if (response?.IsSuccess == true)
            {
                return Json(new { isSuccess = true, data = response.ResponseData });
            }

            return Json(new { isSuccess = false, message = response?.Message ?? "Failed to fetch patches" });
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var lineResponse = await _lineService.GetLineByIdAsync(id, session.Token, ct);
                if (lineResponse?.IsSuccess == true && lineResponse.ResponseData != null)
                {
                    var line = lineResponse.ResponseData;
                    
                    // We need the site info to populate the site dropdown and load patches
                    var patchResponse = await _patchService.GetPatchByIdAsync(line.PatchIdFK, session.Token, ct);
                    int siteId = patchResponse?.ResponseData?.SiteIDFK ?? 0;

                    // Fetch sites for dropdown
                    var siteResponse = await _siteService.GetAllSitesAsync(session.Token, ct);
                    ViewBag.Sites = siteResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();
                    ViewBag.SelectedSiteId = siteId;

                    // Fetch patches for the site
                    if (siteId > 0)
                    {
                        var patchesResponse = await _patchService.GetAllPatchesAsync(session.Token, siteId, ct);
                        ViewBag.Patches = patchesResponse?.ResponseData ?? new List<Models.Patch.PatchMaster>();
                    }

                    var editRequest = new LineRequest
                    {
                        LineId = line.LineId,
                        PatchIdFK = line.PatchIdFK,
                        LineCode = line.LineCode ?? string.Empty,
                        Remaks = line.Remaks,
                        IsActive = line.IsActive
                    };

                    return View(editRequest);
                }

                TempData["ErrorMessage"] = lineResponse?.Message ?? "Failed to load line details.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "A connection error occurred. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(LineRequest request, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsForEdit(request.PatchIdFK, ct);
                return View(request);
            }

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _lineService.UpdateLineAsync(request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    TempData["SuccessMessage"] = response.Message ?? "Line updated successfully!";
                    
                    // Fetch siteId to preserve filters
                    var patchResponse = await _patchService.GetPatchByIdAsync(request.PatchIdFK, session.Token, ct);
                    int siteId = patchResponse?.ResponseData?.SiteIDFK ?? 0;
                    
                    return RedirectToAction(nameof(Index), new { siteId = siteId, patchId = request.PatchIdFK });
                }

                ModelState.AddModelError("", response?.Message ?? "Failed to update line. Please try again.");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            await PopulateDropdownsForEdit(request.PatchIdFK, ct);
            return View(request);
        }

        private async Task PopulateDropdownsForEdit(int patchId, CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null) return;

            // Fetch sites
            var siteResponse = await _siteService.GetAllSitesAsync(session.Token, ct);
            ViewBag.Sites = siteResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();

            // Fetch current site for the patch
            var patchDetails = await _patchService.GetPatchByIdAsync(patchId, session.Token, ct);
            if (patchDetails?.IsSuccess == true && patchDetails.ResponseData != null)
            {
                int siteId = patchDetails.ResponseData.SiteIDFK;
                ViewBag.SelectedSiteId = siteId;

                // Load patches for that site
                var patchesResponse = await _patchService.GetAllPatchesAsync(session.Token, siteId, ct);
                ViewBag.Patches = patchesResponse?.ResponseData ?? new List<Models.Patch.PatchMaster>();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var lineResponse = await _lineService.GetLineByIdAsync(id, session.Token, ct);
                if (lineResponse?.IsSuccess == true && lineResponse.ResponseData != null)
                {
                    var line = lineResponse.ResponseData;
                    var deleteRequest = new LineRequest
                    {
                        LineId = line.LineId,
                        PatchIdFK = line.PatchIdFK,
                        LineCode = line.LineCode ?? string.Empty,
                        Remaks = line.Remaks,
                        IsActive = 0 // Soft delete
                    };

                    var response = await _lineService.UpdateLineAsync(deleteRequest, session.Token, ct);

                    if (response?.IsSuccess == true)
                    {
                        TempData["SuccessMessage"] = "Line deleted successfully!";
                        
                        // Fetch siteId to preserve filters
                        var patchResponse = await _patchService.GetPatchByIdAsync(line.PatchIdFK, session.Token, ct);
                        ViewBag.DeletedSiteId = patchResponse?.ResponseData?.SiteIDFK ?? 0;
                        ViewBag.DeletedPatchId = line.PatchIdFK;
                    }
                    else
                    {
                        TempData["ErrorMessage"] = response?.Message ?? "Failed to delete line.";
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = lineResponse?.Message ?? "Line not found.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "A connection error occurred while deleting the line.";
            }

            return RedirectToAction(nameof(Index), new { siteId = ViewBag.DeletedSiteId, patchId = ViewBag.DeletedPatchId });
        }
    }
}
