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
        #region Fields

        private readonly IGapeService _gapeService;
        private readonly ISiteService _siteService;
        private readonly IPatchService _patchService;
        private readonly ILineService _lineService;
        private readonly IVarietyService _varietyService;
        private readonly ILogger<GapeController> _logger;

        #endregion

        #region Constructor

        public GapeController(
            IGapeService gapeService,
            ISiteService siteService,
            IPatchService patchService,
            ILineService lineService,
            IVarietyService varietyService,
            ILogger<GapeController> logger)
        {
            _gapeService = gapeService;
            _siteService = siteService;
            _patchService = patchService;
            _lineService = lineService;
            _varietyService = varietyService;
            _logger = logger;
        }

        #endregion

        #region Index

        [HttpGet]
        public async Task<IActionResult> Index(int? siteId, int? patchId, int? lineId, CancellationToken ct)
        {
            _logger.LogInformation("Gape Index accessed. SiteId: {SiteId}, PatchId: {PatchId}, LineId: {LineId}",
                siteId, patchId, lineId);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Gape Index.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var siteResponse = await _siteService.GetAllSitesAsync(session.Token, ct);
                ViewBag.Sites = siteResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();

                ViewBag.SelectedSiteId = siteId;
                ViewBag.SelectedPatchId = patchId;
                ViewBag.SelectedLineId = lineId;

                List<GapeMaster> gapes = new();

                if (lineId.HasValue)
                {
                    var response = await _gapeService.GetAllGapesAsync(session.Token, lineId.Value, ct);

                    if (response?.IsSuccess == true)
                    {
                        gapes = response.ResponseData ?? new();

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
                        _logger.LogWarning("Failed to load gape list. Message: {Message}", response?.Message);
                        ViewBag.Error = response?.Message ?? "Failed to load gap list.";
                    }
                }

                return View(gapes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in Gape Index.");
                ViewBag.Error = "A connection error occurred. Please try again later.";
                return View(new List<GapeMaster>());
            }
        }

        #endregion

        #region Add

        [HttpGet]
        public async Task<IActionResult> Add(int? siteId, int? patchId, int? lineId, CancellationToken ct)
        {
            _logger.LogInformation("Gape Add GET accessed.");

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Gape Add GET.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                await PopulateDropdowns(siteId ?? 0, patchId ?? 0, session.Token, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dropdowns in Gape Add GET.");
                ViewBag.Error = "Failed to load initial data. Please try again.";
            }

            return View(new GapeRequest { LineIdFK = lineId ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(GapeRequest request, int siteId, int patchId, CancellationToken ct)
        {
            _logger.LogInformation("Gape Add POST triggered for LineId: {LineId}", request?.LineIdFK);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Gape Add POST.");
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
                    _logger.LogInformation("Gape added successfully. GapCode: {GapCode}", request?.GapCode);
                    TempData["SuccessMessage"] = response.Message ?? "Gape entry added successfully!";
                    return RedirectToAction(nameof(Add), new { siteId, patchId, lineId = request.LineIdFK });
                }

                _logger.LogWarning("Failed to add gape. Message: {Message}", response?.Message);
                ModelState.AddModelError("", response?.Message ?? "Failed to add gape entry. Please try again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while adding gape.");
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            await PopulateDropdowns(siteId, patchId, session.Token, ct);
            return View(request);
        }

        #endregion

        #region Edit

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            _logger.LogInformation("Gape Edit GET called. Id: {Id}", id);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Gape Edit GET.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var gapeResponse = await _gapeService.GetGapeByIdAsync(id, session.Token, ct);

                if (gapeResponse?.IsSuccess == true && gapeResponse.ResponseData != null)
                {
                    var gape = gapeResponse.ResponseData;

                    // Fetch Line and Patch details to get siteId and patchId for dropdowns
                    var lineResponse = await _lineService.GetLineByIdAsync(gape.LineIdFK, session.Token, ct);
                    int patchId = lineResponse?.ResponseData?.PatchIdFK ?? 0;
                    
                    int siteId = 0;
                    if (patchId > 0)
                    {
                        var patchResponse = await _patchService.GetPatchByIdAsync(patchId, session.Token, ct);
                        siteId = patchResponse?.ResponseData?.SiteIDFK ?? 0;
                    }

                    // Populate all dropdowns (Varieties, Sites, Patches, Lines)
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

                _logger.LogWarning("Failed to load gape details. Id: {Id}", id);
                TempData["ErrorMessage"] = gapeResponse?.Message ?? "Failed to load gape details.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in Gape Edit GET.");
                TempData["ErrorMessage"] = "A connection error occurred. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GapeRequest request, int siteId, int patchId, CancellationToken ct)
        {
            _logger.LogInformation("Gape Edit POST called. GapId: {GapId}", request?.GapId);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Gape Edit POST.");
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
                    _logger.LogInformation("Gape updated successfully. GapId: {GapId}", request?.GapId);
                    TempData["SuccessMessage"] = response.Message ?? "Gape entry updated successfully!";
                    return RedirectToAction(nameof(Index), new { siteId, patchId, lineId = request.LineIdFK });
                }

                _logger.LogWarning("Failed to update gape. GapId: {GapId}", request?.GapId);
                ModelState.AddModelError("", response?.Message ?? "Failed to update gape entry.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while updating gape.");
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            await PopulateDropdowns(siteId, patchId, session.Token, ct);
            return View(request);
        }

        #endregion

        #region Delete

        [HttpGet]
        public IActionResult Delete()
        {
            // Redirect to index if someone hits /Gape/Delete directly
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            _logger.LogInformation("Gape Delete called. Id: {Id}", id);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Gape Delete.");
                return RedirectToAction("Login", "Auth");
            }

            int? siteId = null, patchId = null, lineId = null;

            try
            {
                var gapeResponse = await _gapeService.GetGapeByIdAsync(id, session.Token, ct);

                if (gapeResponse?.IsSuccess == true && gapeResponse.ResponseData != null)
                {
                    var gape = gapeResponse.ResponseData;
                    lineId = gape.LineIdFK;

                    // Fetch Line and Patch details to get siteId and patchId for redirection
                    var lineResponse = await _lineService.GetLineByIdAsync(gape.LineIdFK, session.Token, ct);
                    if (lineResponse?.IsSuccess == true && lineResponse.ResponseData != null)
                    {
                        patchId = lineResponse.ResponseData.PatchIdFK;
                        var patchResponse = await _patchService.GetPatchByIdAsync(patchId.Value, session.Token, ct);
                        if (patchResponse?.IsSuccess == true && patchResponse.ResponseData != null)
                        {
                            siteId = patchResponse.ResponseData.SiteIDFK;
                        }
                    }

                    var deleteRequest = new GapeRequest
                    {
                        GapId = gape.GapId,
                        LineIdFK = gape.LineIdFK,
                        GapCode = gape.GapCode,
                        NoOfTrees = gape.NoOfTrees ?? 0,
                        TreeVariety = gape.TreeVariety,
                        Remaks = gape.Remaks,
                        IsActive = 0 // Soft delete
                    };

                    var response = await _gapeService.UpdateGapeAsync(deleteRequest, session.Token, ct);

                    if (response?.IsSuccess == true)
                    {
                        _logger.LogInformation("Gape soft deleted successfully. Id: {Id}", id);
                        TempData["SuccessMessage"] = response.Message ?? "Gape entry deleted successfully!";
                    }
                    else
                    {
                        _logger.LogWarning("Failed to delete gape. Id: {Id}, Message: {Message}", id, response?.Message);
                        TempData["ErrorMessage"] = response?.Message ?? "Failed to delete gape entry.";
                    }
                }
                else
                {
                    _logger.LogWarning("Gape not found for delete. Id: {Id}", id);
                    TempData["ErrorMessage"] = gapeResponse?.Message ?? "Gape record not found.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while deleting gape. Id: {Id}", id);
                TempData["ErrorMessage"] = "A connection error occurred. Please try again.";
            }

            return RedirectToAction(nameof(Index), new { siteId, patchId, lineId });
        }

        #endregion


        #region Private Methods

        private async Task PopulateDropdowns(int siteId, int patchId, string token, CancellationToken ct)
        {
            _logger.LogInformation("Populating dropdowns. SiteId: {SiteId}, PatchId: {PatchId}", siteId, patchId);

            var varietyResponse = await _varietyService.GetAllVarietiesAsync(token, ct);
            ViewBag.Varieties = varietyResponse?.ResponseData ?? new List<AbraqNurseryUI.Models.Variety.VarietyMaster>();

            var siteResponse = await _siteService.GetAllSitesAsync(token, ct);
            ViewBag.Sites = siteResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();
            ViewBag.SelectedSiteId = siteId;

            if (siteId > 0)
            {
                var patchResponse = await _patchService.GetAllPatchesAsync(token, siteId, ct);
                ViewBag.Patches = patchResponse?.ResponseData ?? new List<Models.Patch.PatchMaster>();
                ViewBag.SelectedPatchId = patchId;
            }

            if (patchId > 0)
            {
                var lineResponse = await _lineService.GetAllLinesAsync(token, patchId, ct);
                ViewBag.Lines = lineResponse?.ResponseData ?? new List<Models.Line.LineMaster>();
            }
        }

        #endregion

        #region AJAX Actions

        [HttpGet]
        [Route("Gape/GetPatchesBySite")]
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

        [HttpGet]
        [Route("Gape/GetLinesByPatch")]
        public async Task<JsonResult> GetLinesByPatch(int patchId)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return Json(new { isSuccess = false, message = "Session expired." });
            }

            try
            {
                var response = await _lineService.GetAllLinesAsync(session.Token, patchId, CancellationToken.None);
                if (response?.IsSuccess == true)
                {
                    return Json(new { isSuccess = true, data = response.ResponseData });
                }
                return Json(new { isSuccess = false, message = response?.Message ?? "Failed to load lines." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching lines for patch {PatchId}", patchId);
                return Json(new { isSuccess = false, message = "A connection error occurred." });
            }
        }

        #endregion
    }
}
