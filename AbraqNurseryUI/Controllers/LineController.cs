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
        #region Fields

        private readonly ILineService _lineService;
        private readonly ISiteService _siteService;
        private readonly IPatchService _patchService;
        private readonly ILogger<LineController> _logger;

        #endregion

        #region Constructor

        public LineController(
            ILineService lineService,
            ISiteService siteService,
            IPatchService patchService,
            ILogger<LineController> logger)
        {
            _lineService = lineService;
            _siteService = siteService;
            _patchService = patchService;
            _logger = logger;
        }

        #endregion

        #region Index

        [HttpGet]
        public async Task<IActionResult> Index(int? siteId, int? patchId, CancellationToken ct)
        {
            _logger.LogInformation("Line Index accessed. SiteId: {SiteId}, PatchId: {PatchId}", siteId, patchId);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Line Index.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var siteResponse = await _siteService.GetAllSitesAsync(session.Token, ct);
                ViewBag.Sites = siteResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();
                ViewBag.SelectedSiteId = siteId;
                ViewBag.SelectedPatchId = patchId;

                List<LineMaster> lines = new();

                if (patchId.HasValue)
                {
                    var response = await _lineService.GetAllLinesAsync(session.Token, patchId.Value, ct);

                    if (response?.IsSuccess == true)
                    {
                        lines = response.ResponseData ?? new();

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
                        _logger.LogWarning("Failed to load line list. Message: {Message}", response?.Message);
                        ViewBag.Error = response?.Message ?? "Failed to load line list.";
                    }
                }

                return View(lines);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in Line Index.");
                ViewBag.Error = "A connection error occurred. Please try again later.";
                return View(new List<LineMaster>());
            }
        }

        #endregion

        #region Add

        [HttpGet]
        public async Task<IActionResult> Add(int? siteId, int? patchId, CancellationToken ct)
        {
            _logger.LogInformation("Line Add GET accessed.");

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Line Add GET.");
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
            _logger.LogInformation("Line Add POST triggered. PatchId: {PatchId}", request?.PatchIdFK);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Line Add POST.");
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
                    _logger.LogInformation("Line added successfully. LineCode: {LineCode}", request?.LineCode);

                    TempData["SuccessMessage"] = response.Message ?? "Line added successfully!";

                    var patchResponse = await _patchService.GetPatchByIdAsync(request.PatchIdFK, session.Token, ct);
                    int siteId = patchResponse?.ResponseData?.SiteIDFK ?? 0;

                    return RedirectToAction(nameof(Add), new { siteId, patchId = request.PatchIdFK });
                }

                _logger.LogWarning("Failed to add line. Message: {Message}", response?.Message);
                ModelState.AddModelError("", response?.Message ?? "Failed to add line.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while adding line.");
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            var sitesRestatResponse = await _siteService.GetAllSitesAsync(session.Token, ct);
            ViewBag.Sites = sitesRestatResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();
            return View(request);
        }

        #endregion

        #region Edit

        [HttpGet]
        [Route("Line/Edit/{id}")]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            _logger.LogInformation("Line Edit GET called. Id: {Id}", id);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Line Edit GET.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var lineResponse = await _lineService.GetLineByIdAsync(id, session.Token, ct);

                if (lineResponse?.IsSuccess == true && lineResponse.ResponseData != null)
                {
                    var line = lineResponse.ResponseData;

                    var patchResponse = await _patchService.GetPatchByIdAsync(line.PatchIdFK, session.Token, ct);
                    int siteId = patchResponse?.ResponseData?.SiteIDFK ?? 0;

                    var siteResponse = await _siteService.GetAllSitesAsync(session.Token, ct);
                    ViewBag.Sites = siteResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();
                    ViewBag.SelectedSiteId = siteId;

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

                _logger.LogWarning("Failed to load line details. Id: {Id}", id);
                TempData["ErrorMessage"] = lineResponse?.Message ?? "Failed to load line details.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred in Line Edit GET.");
                TempData["ErrorMessage"] = "A connection error occurred.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [Route("Line/Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(LineRequest request, CancellationToken ct)
        {
            _logger.LogInformation("Line Edit POST triggered. LineId: {LineId}", request?.LineId);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Line Edit POST.");
                return RedirectToAction("Login", "Auth");
            }

            if (!ModelState.IsValid)
            {
                await PopulateBranchDropdowns(request.PatchIdFK, session.Token, ct);
                return View(request);
            }

            try
            {
                var response = await _lineService.UpdateLineAsync(request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    _logger.LogInformation("Line updated successfully. LineId: {LineId}", request?.LineId);
                    TempData["SuccessMessage"] = response.Message ?? "Line updated successfully!";

                    var patchResponse = await _patchService.GetPatchByIdAsync(request.PatchIdFK, session.Token, ct);
                    int siteId = patchResponse?.ResponseData?.SiteIDFK ?? 0;

                    return RedirectToAction(nameof(Index), new { siteId, patchId = request.PatchIdFK });
                }

                _logger.LogWarning("Failed to update line. Message: {Message}", response?.Message);
                ModelState.AddModelError("", response?.Message ?? "Failed to update line.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while updating line.");
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            await PopulateBranchDropdowns(request.PatchIdFK, session.Token, ct);
            return View(request);
        }

        private async Task PopulateBranchDropdowns(int patchId, string token, CancellationToken ct)
        {
            var patchResponse = await _patchService.GetPatchByIdAsync(patchId, token, ct);
            int siteId = patchResponse?.ResponseData?.SiteIDFK ?? 0;

            var siteResponse = await _siteService.GetAllSitesAsync(token, ct);
            ViewBag.Sites = siteResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();
            ViewBag.SelectedSiteId = siteId;

            if (siteId > 0)
            {
                var patchesResponse = await _patchService.GetAllPatchesAsync(token, siteId, ct);
                ViewBag.Patches = patchesResponse?.ResponseData ?? new List<Models.Patch.PatchMaster>();
            }
        }

        #endregion

        #region Delete

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            _logger.LogInformation("Line Delete called. Id: {Id}", id);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Line Delete.");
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
                        IsActive = 0
                    };

                    var response = await _lineService.UpdateLineAsync(deleteRequest, session.Token, ct);

                    if (response?.IsSuccess == true)
                    {
                        _logger.LogInformation("Line soft deleted successfully. Id: {Id}", id);
                        TempData["SuccessMessage"] = "Line deleted successfully!";

                        var patchResponse = await _patchService.GetPatchByIdAsync(line.PatchIdFK, session.Token, ct);
                        ViewBag.DeletedSiteId = patchResponse?.ResponseData?.SiteIDFK ?? 0;
                        ViewBag.DeletedPatchId = line.PatchIdFK;
                    }
                    else
                    {
                        _logger.LogWarning("Failed to delete line. Id: {Id}", id);
                        TempData["ErrorMessage"] = response?.Message ?? "Failed to delete line.";
                    }
                }
                else
                {
                    _logger.LogWarning("Line not found for delete. Id: {Id}", id);
                    TempData["ErrorMessage"] = lineResponse?.Message ?? "Line not found.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while deleting line.");
                TempData["ErrorMessage"] = "A connection error occurred while deleting the line.";
            }

            return RedirectToAction(nameof(Index),
                new { siteId = ViewBag.DeletedSiteId, patchId = ViewBag.DeletedPatchId });
        }

        #endregion

        #region AJAX Actions

        [HttpGet]
        [Route("Line/GetPatchesBySite")]
        public async Task<JsonResult> GetPatchesBySite(int siteId)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return Json(new { isSuccess = false, message = "Session expired." });
            }

            try
            {
                var response = await _patchService.GetAllPatchesAsync(session.Token, siteId, CancellationToken.None);
                if (response?.IsSuccess == true)
                {
                    return Json(new { isSuccess = true, data = response.ResponseData });
                }
                return Json(new { isSuccess = false, message = response?.Message ?? "Failed to load patches." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching patches for site {SiteId}", siteId);
                return Json(new { isSuccess = false, message = "A connection error occurred." });
            }
        }

        #endregion
    }
}
