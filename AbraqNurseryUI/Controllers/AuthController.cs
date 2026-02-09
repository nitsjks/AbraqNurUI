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
        private readonly IAuthService _authService;
        private readonly ApiOptions _apiOptions;
        private readonly IConfiguration _configuration;

        public AuthController(
            IAuthService authService,
            IOptions<ApiOptions> apiOptions,
            IConfiguration configuration)
        {
            _authService = authService;
            _apiOptions = apiOptions.Value;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Clear existing session to ensure fresh state if they hit Login page
            // This can help resolve some HTTP 400 issues with stale session cookies
            if (HttpContext.Session.Keys.Any())
            {
                HttpContext.Session.Clear();
            }

            var viewModel = new LoginViewModel
            {
                LoginRequest = new LoginRequest()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            [Bind(Prefix = "LoginRequest")] LoginRequest request,
            CancellationToken cancellationToken)
        {

            if (!ModelState.IsValid)
            {
                return ReturnLoginView(request);
            }

            try
            {
                var loginResponse = await _authService.LoginAsync(request, cancellationToken);

                if (loginResponse?.IsSuccess == true && loginResponse.ResponseData is not null)
                {
                    var session = new UserSession
                    {
                        UserId = loginResponse.ResponseData.UserId,
                        UserName = loginResponse.ResponseData.UserName,
                        FullName = loginResponse.ResponseData.UserFullName,
                        Email = loginResponse.ResponseData.UserEmail,
                        Phone = loginResponse.ResponseData.UserPhoneNo,
                        UserTypeId = loginResponse.ResponseData.UserTypeId.ToString(),
                        UserTypeName = "", // Backend no longer provides this, set a default or leave empty
                        Token = loginResponse.ResponseData.Token
                    };

                    HttpContext.Session.SetObject(SessionKeys.UserSession, session);

                    return RedirectToAction("Index", "Dashboard");
                }

                ModelState.AddModelError("", loginResponse?.Message ?? "Invalid username or password.");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Unable to connect to server. Please try again later.");
            }

            return ReturnLoginView(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }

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
    }
}
