using AbraqNurseryUI.Models.Auth;
using AbraqNurseryUI.Options;
using Microsoft.Extensions.Options;

namespace AbraqNurseryUI.Services.Auth
{
    public class AuthService : BaseApiClient, IAuthService
    {
        public AuthService(HttpClient httpClient, IOptions<ApiOptions> options) : base(httpClient, options) { }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint(Options.Endpoints.Login);
            var response = await HttpClient.PostAsJsonAsync(endpoint, request, ct);
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<LoginResponse>(ct)
                : new LoginResponse { IsSuccess = false, Message = $"Login failed: {(int)response.StatusCode}" };
        }
    }
}
