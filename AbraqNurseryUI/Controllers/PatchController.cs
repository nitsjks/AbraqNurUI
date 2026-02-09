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
        private readonly IPatchService _patchService;
        private readonly ISiteService _siteService;

        public PatchController(IPatchService patchService, ISiteService siteService)
        {
            _patchService = patchService;
            _siteService = siteService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? siteId, CancellationToken ct)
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
                var sites = siteResponse?.ResponseData ?? new List<Models.Site.SiteMaster>();
                ViewBag.Sites = sites;
                ViewBag.SelectedSiteId = siteId;

                // Only load patches if a site is selected
                if (siteId.HasValue)
                {
                    var response = await _patchService.GetAllPatchesAsync(session.Token, siteId, ct);
                    if (response?.IsSuccess == true && response.ResponseData != null)
                    {
                        // Map site names to patches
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
                    
                    ViewBag.Error = response?.Message ?? "Failed to load patch list.";
                }
            }
            catch (Exception)
            {
                ViewBag.Error = "A connection error occurred. Please try again later.";
                ViewBag.Sites = new List<Models.Site.SiteMaster>();
            }

            // Return empty list if no site selected or on error
            return View(new List<PatchMaster>());
        }

        [HttpGet]
        public async Task<IActionResult> Add(CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                // Fetch site list for dropdown
                var siteResponse = await _siteService.GetAllSitesAsync(session.Token, ct);
                if (siteResponse?.IsSuccess == true && siteResponse.ResponseData != null)
                {
                    ViewBag.Sites = siteResponse.ResponseData;
                }
                else
                {
                    ViewBag.Sites = new List<Models.Site.SiteMaster>();
                    ViewBag.Error = "Failed to load site list for dropdown.";
                }
            }
            catch (Exception)
            {
                ViewBag.Sites = new List<Models.Site.SiteMaster>();
                ViewBag.Error = "A connection error occurred while loading sites.";
            }

            return View(new PatchRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(PatchRequest request, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                // Reload sites for dropdown
                await LoadSitesForDropdown(ct);
                return View(request);
            }

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _patchService.AddPatchAsync(request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    TempData["SuccessMessage"] = response.Message ?? "Patch added successfully!";
                    ModelState.Clear();
                    await LoadSitesForDropdown(ct);
                    return View(new PatchRequest());
                }

                ModelState.AddModelError("", response?.Message ?? "Failed to add patch. Please try again.");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            await LoadSitesForDropdown(ct);
            return View(request);
        }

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
                catch
                {
                    ViewBag.Sites = new List<Models.Site.SiteMaster>();
                }
            }
            else
            {
                ViewBag.Sites = new List<Models.Site.SiteMaster>();
            }
        }
    }
}
