using AbraqNurseryUI.Constants;
using AbraqNurseryUI.Extensions;
using AbraqNurseryUI.Filters;
using AbraqNurseryUI.Models.Auth;
using AbraqNurseryUI.Models.Patch;
using AbraqNurseryUI.Services.Patch;
using AbraqNurseryUI.Services.Site;
using Microsoft.AspNetCore.Mvc;

namespace AbraqNurseryUI.Controllers
{
    [SessionCheck]
    public class PatchController : Controller
    {
        #region Fields

        private readonly IPatchService _patchService;
        private readonly ISiteService _siteService;
        private readonly ILogger<PatchController> _logger;

        #endregion

        #region Constructor

        public PatchController(
            IPatchService patchService,
            ISiteService siteService,
            ILogger<PatchController> logger)
        {
            _patchService = patchService;
            _siteService = siteService;
            _logger = logger;
        }

        #endregion

        #region Index

        [HttpGet]
        public async Task<IActionResult> Index(int? siteId, CancellationToken ct)
        {
            _logger.LogInformation("Patch Index accessed. SiteId: {SiteId}", siteId);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Patch Index.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var siteResponse = await _siteService.GetAllSitesAsync(session.Token, ct);
                var sites = siteResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();
                ViewBag.Sites = sites;
                ViewBag.SelectedSiteId = siteId;

                if (siteId.HasValue)
                {
                    var response = await _patchService.GetAllPatchesAsync(session.Token, siteId, ct);

                    if (response?.IsSuccess == true && response.ResponseData != null)
                    {
                        foreach (var patch in response.ResponseData)
                        {
                            var site = sites.FirstOrDefault(s => s.SiteId == patch.SiteIDFK);
                            if (site != null)
                            {
                                patch.SiteName = site.SiteName;
                            }
                        }

                        return View(response.ResponseData);
                    }

                    _logger.LogWarning("Failed to load patch list. Message: {Message}", response?.Message);
                    ViewBag.Error = response?.Message ?? "Failed to load patch list.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in Patch Index.");
                ViewBag.Error = "A connection error occurred. Please try again later.";
                ViewBag.Sites = new List<Models.Site.SiteMaster>();
            }

            return View(new List<PatchMaster>());
        }

        #endregion

        #region Add

        [HttpGet]
        public async Task<IActionResult> Add(int? siteId, CancellationToken ct)
        {
            _logger.LogInformation("Patch Add GET accessed. SiteId: {SiteId}", siteId);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Patch Add GET.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var siteResponse = await _siteService.GetAllSitesAsync(session.Token, ct);

                if (siteResponse?.IsSuccess == true && siteResponse.ResponseData != null)
                {
                    ViewBag.Sites = siteResponse.ResponseData;
                }
                else
                {
                    _logger.LogWarning("Failed to load sites for Patch Add dropdown.");
                    ViewBag.Sites = new List<Models.Site.SiteMaster>();
                    ViewBag.Error = "Failed to load site list for dropdown.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in Patch Add GET.");
                ViewBag.Sites = new List<Models.Site.SiteMaster>();
                ViewBag.Error = "A connection error occurred while loading sites.";
            }

            return View(new PatchRequest { SiteIDFK = siteId ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(PatchRequest request, CancellationToken ct)
        {
            _logger.LogInformation("Patch Add POST triggered. SiteId: {SiteId}", request?.SiteIDFK);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState invalid in Patch Add POST.");
                await LoadSitesForDropdown(ct);
                return View(request);
            }

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Patch Add POST.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _patchService.AddPatchAsync(request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    _logger.LogInformation("Patch added successfully. PatchCode: {PatchCode}", request?.PatchCode);

                    TempData["SuccessMessage"] = response.Message ?? "Patch added successfully!";
                    return RedirectToAction(nameof(Add), new { siteId = request.SiteIDFK });
                }

                _logger.LogWarning("Failed to add patch. Message: {Message}", response?.Message);
                ModelState.AddModelError("", response?.Message ?? "Failed to add patch. Please try again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while adding patch.");
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            await LoadSitesForDropdown(ct);
            return View(request);
        }

        #endregion

        #region Edit

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            _logger.LogInformation("Patch Edit GET called. Id: {Id}", id);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Patch Edit GET.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                await LoadSitesForDropdown(ct);

                var response = await _patchService.GetPatchByIdAsync(id, session.Token, ct);

                if (response?.IsSuccess == true && response.ResponseData != null)
                {
                    var editRequest = new PatchRequest
                    {
                        PatchID = response.ResponseData.PatchID,
                        SiteIDFK = response.ResponseData.SiteIDFK,
                        PatchCode = response.ResponseData.PatchCode ?? string.Empty,
                        Area = response.ResponseData.Area ?? 0,
                        Remaks = response.ResponseData.Remaks,
                        IsActive = response.ResponseData.IsActive ?? 1
                    };

                    return View(editRequest);
                }

                _logger.LogWarning("Failed to load patch details. Id: {Id}", id);
                TempData["ErrorMessage"] = response?.Message ?? "Failed to load patch details.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred in Patch Edit GET.");
                TempData["ErrorMessage"] = "A connection error occurred. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PatchRequest request, CancellationToken ct)
        {
            _logger.LogInformation("Patch Edit POST triggered. PatchId: {PatchId}", request?.PatchID);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState invalid in Patch Edit POST.");
                await LoadSitesForDropdown(ct);
                return View(request);
            }

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Patch Edit POST.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _patchService.UpdatePatchAsync(request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    _logger.LogInformation("Patch updated successfully. PatchId: {PatchId}", request?.PatchID);

                    TempData["SuccessMessage"] = response.Message ?? "Patch updated successfully!";
                    return RedirectToAction(nameof(Index), new { siteId = request.SiteIDFK });
                }

                _logger.LogWarning("Failed to update patch. Message: {Message}", response?.Message);
                ModelState.AddModelError("", response?.Message ?? "Failed to update patch. Please try again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while updating patch.");
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            await LoadSitesForDropdown(ct);
            return View(request);
        }

        #endregion

        #region Delete

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            _logger.LogInformation("Patch Delete called. Id: {Id}", id);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Patch Delete.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var patchResponse = await _patchService.GetPatchByIdAsync(id, session.Token, ct);

                if (patchResponse?.IsSuccess == true && patchResponse.ResponseData != null)
                {
                    var patch = patchResponse.ResponseData;

                    var deleteRequest = new PatchRequest
                    {
                        PatchID = patch.PatchID,
                        SiteIDFK = patch.SiteIDFK,
                        PatchCode = patch.PatchCode ?? string.Empty,
                        Area = patch.Area ?? 0,
                        Remaks = patch.Remaks,
                        IsActive = 0
                    };

                    var response = await _patchService.UpdatePatchAsync(deleteRequest, session.Token, ct);

                    if (response?.IsSuccess == true)
                    {
                        _logger.LogInformation("Patch soft deleted successfully. Id: {Id}", id);

                        TempData["SuccessMessage"] = "Patch deleted successfully!";
                        ViewBag.DeletedSiteId = patch.SiteIDFK;
                    }
                    else
                    {
                        _logger.LogWarning("Failed to delete patch. Id: {Id}", id);
                        TempData["ErrorMessage"] = response?.Message ?? "Failed to delete patch.";
                    }
                }
                else
                {
                    _logger.LogWarning("Patch not found for delete. Id: {Id}", id);
                    TempData["ErrorMessage"] = patchResponse?.Message ?? "Patch not found.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while deleting patch.");
                TempData["ErrorMessage"] = "A connection error occurred while deleting the patch.";
            }

            return RedirectToAction(nameof(Index), new { siteId = ViewBag.DeletedSiteId });
        }

        #endregion

        #region Private Methods

        private async Task LoadSitesForDropdown(CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);

            if (session != null && !string.IsNullOrWhiteSpace(session.Token))
            {
                try
                {
                    var siteResponse = await _siteService.GetAllSitesAsync(session.Token, ct);
                    ViewBag.Sites = siteResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error loading sites for dropdown.");
                    ViewBag.Sites = new List<Models.Site.SiteMaster>();
                }
            }
            else
            {
                ViewBag.Sites = new List<Models.Site.SiteMaster>();
            }
        }

        #endregion
    }
}
