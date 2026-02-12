using AbraqNurseryUI.Constants;
using AbraqNurseryUI.Extensions;
using AbraqNurseryUI.Filters;
using AbraqNurseryUI.Models.Auth;
using AbraqNurseryUI.Models.Site;
using AbraqNurseryUI.Services.Site;
using Microsoft.AspNetCore.Mvc;

namespace AbraqNurseryUI.Controllers
{
    [SessionCheck]
    public class SiteController : Controller
    {
        #region Fields

        private readonly ISiteService _siteService;
        private readonly ILogger<SiteController> _logger;

        #endregion

        #region Constructor

        public SiteController(
            ISiteService siteService,
            ILogger<SiteController> logger)
        {
            _siteService = siteService;
            _logger = logger;
        }

        #endregion

        #region Index

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            _logger.LogInformation("Site Index accessed.");

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Site Index.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _siteService.GetAllSitesAsync(session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    _logger.LogInformation("Site list loaded successfully.");
                    return View(response.ResponseData ?? new List<SiteMaster>());
                }

                _logger.LogWarning("Failed to load site list. Message: {Message}", response?.Message);
                ViewBag.Error = response?.Message ?? "Failed to load site list.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in Site Index.");
                ViewBag.Error = "A connection error occurred. Please try again later.";
            }

            return View(new List<SiteMaster>());
        }

        #endregion

        #region Add

        [HttpGet]
        public IActionResult Add()
        {
            _logger.LogInformation("Site Add GET accessed.");
            return View(new SiteRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(SiteRequest request, CancellationToken ct)
        {
            _logger.LogInformation("Site Add POST triggered. SiteName: {SiteName}", request?.SiteName);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState invalid in Site Add POST.");
                return View(request);
            }

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Site Add POST.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _siteService.AddSiteAsync(request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    _logger.LogInformation("Site added successfully. SiteName: {SiteName}", request?.SiteName);

                    TempData["SuccessMessage"] = response.Message ?? "Site added successfully!";
                    ModelState.Clear();
                    return View(new SiteRequest());
                }

                _logger.LogWarning("Failed to add site. Message: {Message}", response?.Message);
                ModelState.AddModelError("", response?.Message ?? "Failed to add site. Please try again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while adding site.");
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            return View(request);
        }

        #endregion

        #region Edit

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            _logger.LogInformation("Site Edit GET called. Id: {Id}", id);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Site Edit GET.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _siteService.GetSiteByIdAsync(id, session.Token, ct);

                if (response?.IsSuccess == true && response.ResponseData != null)
                {
                    var siteRequest = new SiteRequest
                    {
                        SiteName = response.ResponseData.SiteName ?? string.Empty,
                        SLocation = response.ResponseData.SLocation ?? string.Empty,
                        TotalLandArea = response.ResponseData.TotalLandArea,
                        SiteInCharge = response.ResponseData.SiteInCharge ?? string.Empty,
                        IsActive = response.ResponseData.IsActive,
                        Remaks = response.ResponseData.Remaks
                    };

                    ViewBag.SiteId = id;
                    return View(siteRequest);
                }

                _logger.LogWarning("Failed to load site details. Id: {Id}", id);
                TempData["ErrorMessage"] = response?.Message ?? "Failed to load site details.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred in Site Edit GET.");
                TempData["ErrorMessage"] = "A connection error occurred. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SiteRequest request, CancellationToken ct)
        {
            _logger.LogInformation("Site Edit POST triggered. Id: {Id}", id);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState invalid in Site Edit POST. Id: {Id}", id);
                ViewBag.SiteId = id;
                return View(request);
            }

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Site Edit POST.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _siteService.UpdateSiteAsync(id, request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    _logger.LogInformation("Site updated successfully. Id: {Id}", id);

                    TempData["SuccessMessage"] = response.Message ?? "Site updated successfully!";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogWarning("Failed to update site. Id: {Id}, Message: {Message}", id, response?.Message);
                ModelState.AddModelError("", response?.Message ?? "Failed to update site. Please try again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while updating site. Id: {Id}", id);
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            ViewBag.SiteId = id;
            return View(request);
        }

        #endregion

        #region Delete

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            _logger.LogInformation("Site Delete called. Id: {Id}", id);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Site Delete.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _siteService.DeleteSiteAsync(id, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    _logger.LogInformation("Site deleted successfully. Id: {Id}", id);
                    TempData["SuccessMessage"] = response.Message ?? "Site deleted successfully!";
                }
                else
                {
                    _logger.LogWarning("Failed to delete site. Id: {Id}, Message: {Message}", id, response?.Message);
                    TempData["ErrorMessage"] = response?.Message ?? "Failed to delete site.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while deleting site. Id: {Id}", id);
                TempData["ErrorMessage"] = "A connection error occurred. Please try again later.";
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
