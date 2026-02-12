using AbraqNurseryUI.Constants;
using AbraqNurseryUI.Extensions;
using AbraqNurseryUI.Filters;
using AbraqNurseryUI.Models.Auth;
using AbraqNurseryUI.Models.Gape;
using AbraqNurseryUI.Services.Gape;
using AbraqNurseryUI.Services.Line;
using AbraqNurseryUI.Services.Patch;
using AbraqNurseryUI.Services.Site;
using AbraqNurseryUI.Services.Variety;
using Microsoft.AspNetCore.Mvc;

namespace AbraqNurseryUI.Controllers
{
    [SessionCheck]
    public class GapeController : Controller
    {
        private readonly IGapeService _gapeService;
        private readonly ISiteService _siteService;
        private readonly IPatchService _patchService;
        private readonly ILineService _lineService;
        private readonly IVarietyService _varietyService;

        public GapeController(
            IGapeService gapeService,
            ISiteService siteService,
            IPatchService patchService,
            ILineService lineService,
            IVarietyService varietyService)
        {
            _gapeService = gapeService;
            _siteService = siteService;
            _patchService = patchService;
            _lineService = lineService;
            _varietyService = varietyService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? siteId, int? patchId, int? lineId, CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                // Load sites for filter
                var siteResponse = await _siteService.GetAllSitesAsync(session.Token, ct);
                ViewBag.Sites = siteResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();
                ViewBag.SelectedSiteId = siteId;
                ViewBag.SelectedPatchId = patchId;
                ViewBag.SelectedLineId = lineId;

                List<GapeMaster> gapes = new List<GapeMaster>();

                if (lineId.HasValue)
                {
                    var response = await _gapeService.GetAllGapesAsync(session.Token, lineId.Value, ct);
                    if (response?.IsSuccess == true)
                    {
                        gapes = response.ResponseData ?? new List<GapeMaster>();
                        
                        // Fetch line details to show LineCode in the table
                        var lineResponse = await _lineService.GetLineByIdAsync(lineId.Value, session.Token, ct);
                        if (lineResponse?.IsSuccess == true && lineResponse.ResponseData != null)
                        {
                            foreach (var gap in gapes)
                            {
                                gap.LineCode = lineResponse.ResponseData.LineCode;
                            }
                        }
                    }
                    else
                    {
                        ViewBag.Error = response?.Message ?? "Failed to load gap list.";
                    }
                }

                return View(gapes);
            }
            catch (Exception)
            {
                ViewBag.Error = "A connection error occurred. Please try again later.";
                return View(new List<GapeMaster>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Add(int? siteId, int? patchId, int? lineId, CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                await PopulateDropdowns(siteId ?? 0, patchId ?? 0, session.Token, ct);
            }
            catch (Exception)
            {
                ViewBag.Error = "Failed to load initial data. Please try again.";
            }

            return View(new GapeRequest { LineIdFK = lineId ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(GapeRequest request, int siteId, int patchId, CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(siteId, patchId, session.Token, ct);
                return View(request);
            }

            try
            {
                var response = await _gapeService.AddGapeAsync(request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    TempData["SuccessMessage"] = response.Message ?? "Gape entry added successfully!";
                    return RedirectToAction(nameof(Add), new { siteId = siteId, patchId = patchId, lineId = request.LineIdFK });
                }

                ModelState.AddModelError("", response?.Message ?? "Failed to add gape entry. Please try again.");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            await PopulateDropdowns(siteId, patchId, session.Token, ct);
            return View(request);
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
                var gapeResponse = await _gapeService.GetGapeByIdAsync(id, session.Token, ct);
                if (gapeResponse?.IsSuccess == true && gapeResponse.ResponseData != null)
                {
                    var gape = gapeResponse.ResponseData;

                    // To pre-populate dropdowns, we need to trace back from Line -> Patch -> Site
                    var lineResponse = await _lineService.GetLineByIdAsync(gape.LineIdFK, session.Token, ct);
                    int siteId = 0;
                    int patchId = 0;

                    if (lineResponse?.IsSuccess == true && lineResponse.ResponseData != null)
                    {
                        patchId = lineResponse.ResponseData.PatchIdFK;
                        var patchResponse = await _patchService.GetPatchByIdAsync(patchId, session.Token, ct);
                        if (patchResponse?.IsSuccess == true && patchResponse.ResponseData != null)
                        {
                            siteId = patchResponse.ResponseData.SiteIDFK;
                        }
                    }

                    await PopulateDropdowns(siteId, patchId, session.Token, ct);

                    var request = new GapeRequest
                    {
                        GapId = gape.GapId,
                        LineIdFK = gape.LineIdFK,
                        NoOfTrees = gape.NoOfTrees ?? 0,
                        TreeVariety = gape.TreeVariety,
                        GapCode = gape.GapCode,
                        IsActive = gape.IsActive ?? 1,
                        Remaks = gape.Remaks
                    };

                    return View(request);
                }

                TempData["ErrorMessage"] = gapeResponse?.Message ?? "Failed to load gape details.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "A connection error occurred. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GapeRequest request, int siteId, int patchId, CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(siteId, patchId, session.Token, ct);
                return View(request);
            }

            try
            {
                var response = await _gapeService.UpdateGapeAsync(request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    TempData["SuccessMessage"] = response.Message ?? "Gape entry updated successfully!";
                    return RedirectToAction(nameof(Index), new { siteId = siteId, patchId = patchId, lineId = request.LineIdFK });
                }

                ModelState.AddModelError("", response?.Message ?? "Failed to update gape entry. Please try again.");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            await PopulateDropdowns(siteId, patchId, session.Token, ct);
            return View(request);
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
                // Fetch the existing record first
                var gapeResponse = await _gapeService.GetGapeByIdAsync(id, session.Token, ct);
                if (gapeResponse?.IsSuccess == true && gapeResponse.ResponseData != null)
                {
                    var gape = gapeResponse.ResponseData;
                    
                    // Create request for update (soft delete)
                    var request = new GapeRequest
                    {
                        GapId = gape.GapId,
                        LineIdFK = gape.LineIdFK,
                        NoOfTrees = gape.NoOfTrees ?? 0,
                        TreeVariety = gape.TreeVariety,
                        GapCode = gape.GapCode,
                        IsActive = 0, // Soft delete
                        Remaks = gape.Remaks
                    };

                    var updateResponse = await _gapeService.UpdateGapeAsync(request, session.Token, ct);

                    if (updateResponse?.IsSuccess == true)
                    {
                        TempData["SuccessMessage"] = "Gape entry deleted successfully!";
                        
                        // Trace back Site/Patch IDs for sticky filters
                        var lineResponse = await _lineService.GetLineByIdAsync(gape.LineIdFK, session.Token, ct);
                        if (lineResponse?.IsSuccess == true && lineResponse.ResponseData != null)
                        {
                            int patchId = lineResponse.ResponseData.PatchIdFK;
                            var patchResponse = await _patchService.GetPatchByIdAsync(patchId, session.Token, ct);
                            if (patchResponse?.IsSuccess == true && patchResponse.ResponseData != null)
                            {
                                ViewBag.DeletedSiteId = patchResponse.ResponseData.SiteIDFK;
                                ViewBag.DeletedPatchId = patchId;
                                ViewBag.DeletedLineId = gape.LineIdFK;
                            }
                        }

                        return RedirectToAction(nameof(Index), new { 
                            siteId = ViewBag.DeletedSiteId, 
                            patchId = ViewBag.DeletedPatchId, 
                            lineId = ViewBag.DeletedLineId 
                        });
                    }

                    TempData["ErrorMessage"] = updateResponse?.Message ?? "Failed to delete gape entry.";
                }
                else
                {
                    TempData["ErrorMessage"] = gapeResponse?.Message ?? "Gape record not found.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "A connection error occurred. Please try again.";
            }

            return RedirectToAction(nameof(Index), new { 
                siteId = ViewBag.DeletedSiteId, 
                patchId = ViewBag.DeletedPatchId, 
                lineId = ViewBag.DeletedLineId 
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetLinesByPatch(int patchId, CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return Json(new { isSuccess = false, message = "Session expired" });
            }

            var response = await _lineService.GetAllLinesAsync(session.Token, patchId, ct);
            if (response?.IsSuccess == true)
            {
                return Json(new { isSuccess = true, data = response.ResponseData });
            }

            return Json(new { isSuccess = false, message = response?.Message ?? "Failed to fetch lines" });
        }

        [HttpGet]
        public async Task<IActionResult> GetPatchesBySite(int siteId, CancellationToken ct)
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

        private async Task PopulateDropdowns(int siteId, int patchId, string token, CancellationToken ct)
        {
            // Fetch varieties from the new Variety management module
            var varietyResponse = await _varietyService.GetAllVarietiesAsync(token, ct);
            ViewBag.Varieties = varietyResponse?.ResponseData ?? new List<AbraqNurseryUI.Models.Variety.VarietyMaster>();

            // Fetch sites
            var siteResponse = await _siteService.GetAllSitesAsync(token, ct);
            ViewBag.Sites = siteResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();
            ViewBag.SelectedSiteId = siteId;

            // Fetch patches if site is selected
            if (siteId > 0)
            {
                var patchResponse = await _patchService.GetAllPatchesAsync(token, siteId, ct);
                ViewBag.Patches = patchResponse?.ResponseData ?? new List<Models.Patch.PatchMaster>();
                ViewBag.SelectedPatchId = patchId;
            }

            // Fetch lines if patch is selected
            if (patchId > 0)
            {
                var lineResponse = await _lineService.GetAllLinesAsync(token, patchId, ct);
                ViewBag.Lines = lineResponse?.ResponseData ?? new List<Models.Line.LineMaster>();
            }
        }
    }
}
