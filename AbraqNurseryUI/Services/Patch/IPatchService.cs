using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Patch;

namespace AbraqNurseryUI.Services.Patch
{
    public interface IPatchService
    {
        Task<ApiResponse<object>?> AddPatchAsync(PatchRequest request, string token, CancellationToken ct = default);
        Task<ApiResponse<List<PatchMaster>>?> GetAllPatchesAsync(string token, int? siteId = null, CancellationToken ct = default);
    }
}
