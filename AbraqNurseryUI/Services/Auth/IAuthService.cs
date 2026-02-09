using AbraqNurseryUI.Models.Auth;

namespace AbraqNurseryUI.Services.Auth
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default);
    }
}
