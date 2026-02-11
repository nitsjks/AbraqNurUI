using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Gape;

namespace AbraqNurseryUI.Services.Gape
{
    public interface IGapeService
    {
        Task<ApiResponse<object>?> AddGapeAsync(GapeRequest request, string token, CancellationToken ct = default);
        Task<ApiResponse<List<GapeMaster>>?> GetAllGapesAsync(string token, int? lineId = null, CancellationToken ct = default);
        Task<ApiResponse<GapeMaster>?> GetGapeByIdAsync(int gapeId, string token, CancellationToken ct = default);
        Task<ApiResponse<object>?> UpdateGapeAsync(GapeRequest request, string token, CancellationToken ct = default);
    }
}
