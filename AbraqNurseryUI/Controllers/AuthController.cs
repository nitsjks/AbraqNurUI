using AbraqNurseryUI.Constants;
using AbraqNurseryUI.Extensions;
using AbraqNurseryUI.Models.Auth;
using AbraqNurseryUI.Options;
using AbraqNurseryUI.Services.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AbraqNurseryUI.Controllers
{
    public class AuthController : Controller
    {
        #region Fields

        private readonly IAuthService _authService;
        private readonly ApiOptions _apiOptions;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;

        #endregion

        #region Constructor

        public AuthController(
            IAuthService authService,
            IOptions<ApiOptions> apiOptions,
            IConfiguration configuration,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _apiOptions = apiOptions.Value;
            _configuration = configuration;
            _logger = logger;
        }

        #endregion

        #region Login (GET)

        [HttpGet]
        public IActionResult Login()
        {
            _logger.LogInformation("Login GET request initiated.");

            if (HttpContext.Session.Keys.Any())
            {
                _logger.LogInformation("Clearing existing session.");
                HttpContext.Session.Clear();
            }

            var viewModel = new LoginViewModel
            {
                LoginRequest = new LoginRequest()
            };

            return View(viewModel);
        }

        #endregion

        #region Login (POST)

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            [Bind(Prefix = "LoginRequest")] LoginRequest request,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation("Login POST request received for Username: {Username}", request?.Username);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState invalid for Username: {Username}", request?.Username);
                return ReturnLoginView(request);
            }

            try
            {
                var loginResponse = await _authService.LoginAsync(request, cancellationToken);

                if (loginResponse?.IsSuccess == true && loginResponse.ResponseData is not null)
                {
                    _logger.LogInformation("Login successful for UserId: {UserId}", loginResponse.ResponseData.UserId);

                    var session = new UserSession
                    {
                        UserId = loginResponse.ResponseData.UserId,
                        UserName = loginResponse.ResponseData.UserName,
                        FullName = loginResponse.ResponseData.UserFullName,
                        Email = loginResponse.ResponseData.UserEmail,
                        Phone = loginResponse.ResponseData.UserPhoneNo,
                        UserTypeId = loginResponse.ResponseData.UserTypeId.ToString(),
                        UserTypeName = "",
                        Token = loginResponse.ResponseData.Token
                    };

                    HttpContext.Session.SetObject(SessionKeys.UserSession, session);

                    return RedirectToAction("Index", "Dashboard");
                }

                _logger.LogWarning("Login failed for Username: {Username}. Message: {Message}",
                    request?.Username,
                    loginResponse?.Message);

                ModelState.AddModelError("", loginResponse?.Message ?? "Invalid username or password.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred during login for Username: {Username}", request?.Username);
                ModelState.AddModelError("", "Unable to connect to server. Please try again later.");
            }

            return ReturnLoginView(request);
        }

        #endregion

        #region Logout

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            _logger.LogInformation("User logged out. Clearing session.");

            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }

        #endregion

        #region Private Methods

        private IActionResult ReturnLoginView(LoginRequest request)
        {
            var model = new LoginViewModel
            {
                LoginRequest = new LoginRequest
                {
                    Username = request.Username,
                    UserPassword = ""
                }
            };

            return View("Login", model);
        }

        #endregion
    }
}
