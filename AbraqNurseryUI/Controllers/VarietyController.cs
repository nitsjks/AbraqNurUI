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
        #region Fields

        private readonly IVarietyService _varietyService;
        private readonly ILogger<VarietyController> _logger;

        #endregion

        #region Constructor

        public VarietyController(
            IVarietyService varietyService,
            ILogger<VarietyController> logger)
        {
            _varietyService = varietyService;
            _logger = logger;
        }

        #endregion

        #region Index

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            _logger.LogInformation("Variety Index accessed.");

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Variety Index.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _varietyService.GetAllVarietiesAsync(session.Token, ct);
                var varieties = response?.ResponseData ?? new List<VarietyMaster>();

                _logger.LogInformation("Variety list loaded. Count: {Count}", varieties.Count);

                return View(varieties);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in Variety Index.");
                TempData["ErrorMessage"] = "A connection error occurred. Please try again.";
                return View(new List<VarietyMaster>());
            }
        }

        #endregion

        #region Add

        [HttpGet]
        public IActionResult Add()
        {
            _logger.LogInformation("Variety Add GET accessed.");
            return View(new VarietyRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(VarietyRequest request, CancellationToken ct)
        {
            _logger.LogInformation("Variety Add POST triggered. VarietyName: {VarietyName}", request?.TreeVarietyName);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Variety Add POST.");
                return RedirectToAction("Login", "Auth");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState invalid in Variety Add POST.");
                return View(request);
            }

            try
            {
                var response = await _varietyService.AddVarietyAsync(request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    _logger.LogInformation("Variety added successfully. VarietyName: {VarietyName}", request?.TreeVarietyName);

                    TempData["SuccessMessage"] = response.Message ?? "Tree variety inserted successfully.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogWarning("Failed to add variety. Message: {Message}", response?.Message);
                ModelState.AddModelError("", response?.Message ?? "Failed to add variety. Please try again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while adding variety.");
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            return View(request);
        }

        #endregion

        #region Edit

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            _logger.LogInformation("Variety Edit GET called. Id: {Id}", id);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Variety Edit GET.");
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _varietyService.GetVarietyByIdAsync(id, session.Token, ct);

                if (response?.IsSuccess == true && response.ResponseData != null)
                {
                    return View(response.ResponseData);
                }

                _logger.LogWarning("Failed to load variety details. Id: {Id}", id);
                TempData["ErrorMessage"] = response?.Message ?? "Failed to load variety details.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred in Variety Edit GET.");
                TempData["ErrorMessage"] = "A connection error occurred. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(VarietyMaster request, CancellationToken ct)
        {
            _logger.LogInformation("Variety Edit POST triggered. Id: {Id}", request?.TreeVarietyId);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Variety Edit POST.");
                return RedirectToAction("Login", "Auth");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState invalid in Variety Edit POST. Id: {Id}", request?.TreeVarietyId);
                return View(request);
            }

            try
            {
                var response = await _varietyService.UpdateVarietyAsync(request, session.Token, ct);

                if (response?.IsSuccess == true)
                {
                    _logger.LogInformation("Variety updated successfully. Id: {Id}", request?.TreeVarietyId);

                    TempData["SuccessMessage"] = response.Message ?? "Tree variety updated successfully.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogWarning("Failed to update variety. Id: {Id}, Message: {Message}",
                    request?.TreeVarietyId, response?.Message);

                ModelState.AddModelError("", response?.Message ?? "Failed to update variety. Please try again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while updating variety. Id: {Id}", request?.TreeVarietyId);
                ModelState.AddModelError("", "A connection error occurred. Please try again later.");
            }

            return View(request);
        }

        #endregion

        #region Delete

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            _logger.LogInformation("Variety Delete called. Id: {Id}", id);

            var session = HttpContext.Session.GetObject<UserSession>(SessionKeys.UserSession);
            if (session == null || string.IsNullOrWhiteSpace(session.Token))
            {
                _logger.LogWarning("Session expired in Variety Delete.");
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
                        _logger.LogInformation("Variety soft deleted successfully. Id: {Id}", id);

                        TempData["SuccessMessage"] = "Tree variety deleted successfully!";
                        return RedirectToAction(nameof(Index));
                    }

                    _logger.LogWarning("Failed to delete variety. Id: {Id}, Message: {Message}",
                        id, updateResponse?.Message);

                    TempData["ErrorMessage"] = updateResponse?.Message ?? "Failed to delete variety.";
                }
                else
                {
                    _logger.LogWarning("Variety not found for delete. Id: {Id}", id);
                    TempData["ErrorMessage"] = response?.Message ?? "Variety record not found.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while deleting variety. Id: {Id}", id);
                TempData["ErrorMessage"] = "A connection error occurred. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
