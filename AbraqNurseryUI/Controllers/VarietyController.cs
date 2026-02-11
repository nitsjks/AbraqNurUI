using AbraqNurseryUI.Constants;
using AbraqNurseryUI.Extensions;
using AbraqNurseryUI.Filters;
using AbraqNurseryUI.Models.Auth;
using AbraqNurseryUI.Models.Variety;
using AbraqNurseryUI.Services.Variety;
using Microsoft.AspNetCore.Mvc;

namespace AbraqNurseryUI.Controllers
{
    [SessionCheck]
    public class VarietyController : Controller
    {
        private readonly IVarietyService _varietyService;

        public VarietyController(IVarietyService varietyService)
        {
            _varietyService = varietyService;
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
                var response = await _varietyService.GetAllVarietiesAsync(session.Token, ct);
                var varieties = response?.ResponseData ?? new List<VarietyMaster>();
                return View(varieties);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "A connection error occurred. Please try again.";
                return View(new List<VarietyMaster>());
            }
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View(new VarietyRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(VarietyRequest request, CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            if (!ModelState.IsValid)
            {
                return View(request);
            }

            try
            {
                var response = await _varietyService.AddVarietyAsync(request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    TempData["SuccessMessage"] = response.Message ?? "Tree variety inserted successfully.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", response?.Message ?? "Failed to add variety. Please try again.");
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
                var response = await _varietyService.GetVarietyByIdAsync(id, session.Token, ct);
                if (response?.IsSuccess == true && response.ResponseData != null)
                {
                    return View(response.ResponseData);
                }

                TempData["ErrorMessage"] = response?.Message ?? "Failed to load variety details.";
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
        public async Task<IActionResult> Edit(VarietyMaster request, CancellationToken ct)
        {
            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                return RedirectToAction("Login", "Auth");
            }

            if (!ModelState.IsValid)
            {
                return View(request);
            }

            try
            {
                var response = await _varietyService.UpdateVarietyAsync(request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    TempData["SuccessMessage"] = response.Message ?? "Tree variety updated successfully.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", response?.Message ?? "Failed to update variety. Please try again.");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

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
                var response = await _varietyService.GetVarietyByIdAsync(id, session.Token, ct);
                if (response?.IsSuccess == true && response.ResponseData != null)
                {
                    var variety = response.ResponseData;
                    variety.IsActive = 0; // Soft delete

                    var updateResponse = await _varietyService.UpdateVarietyAsync(variety, session.Token, ct);

                    if (updateResponse?.IsSuccess == true)
                    {
                        TempData["SuccessMessage"] = "Tree variety deleted successfully!";
                        return RedirectToAction(nameof(Index));
                    }

                    TempData["ErrorMessage"] = updateResponse?.Message ?? "Failed to delete variety.";
                }
                else
                {
                    TempData["ErrorMessage"] = response?.Message ?? "Variety record not found.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "A connection error occurred. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
