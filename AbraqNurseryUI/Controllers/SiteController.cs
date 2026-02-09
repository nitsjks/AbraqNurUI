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
        private readonly ISiteService _siteService;

        public SiteController(ISiteService siteService)
        {
            _siteService = siteService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _siteService.GetAllSitesAsync(session.Token, ct);
                if (response?.IsSuccess == true)
                {
                    return View(response.ResponseData ?? new List<SiteMaster>());
                }
                
                ViewBag.Error = response?.Message ?? "Failed to load site list.";
            }
            catch (Exception)
            {
                ViewBag.Error = "A connection error occurred. Please try again later.";
            }

            return View(new List<SiteMaster>());
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View(new SiteRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(SiteRequest request, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _siteService.AddSiteAsync(request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    TempData["SuccessMessage"] = response.Message ?? "Site added successfully!";
                    ModelState.Clear(); // Clear model state to ensure form resets
                    return View(new SiteRequest()); 
                }

                ModelState.AddModelError("", response?.Message ?? "Failed to add site. Please try again.");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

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

                TempData["ErrorMessage"] = response?.Message ?? "Failed to load site details.";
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
        public async Task<IActionResult> Edit(int id, SiteRequest request, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.SiteId = id;
                return View(request);
            }

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _siteService.UpdateSiteAsync(id, request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    TempData["SuccessMessage"] = response.Message ?? "Site updated successfully!";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", response?.Message ?? "Failed to update site. Please try again.");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            ViewBag.SiteId = id;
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
                var response = await _siteService.DeleteSiteAsync(id, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    TempData["SuccessMessage"] = response.Message ?? "Site deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = response?.Message ?? "Failed to delete site.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "A connection error occurred. Please try again later.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
