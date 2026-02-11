using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Variety;

namespace AbraqNurseryUI.Services.Variety
{
    public interface IVarietyService
    {
        Task<ApiResponse<object>?> AddVarietyAsync(VarietyRequest request, string token, CancellationToken ct = default);
        Task<ApiResponse<List<VarietyMaster>>?> GetAllVarietiesAsync(string token, CancellationToken ct = default);
        Task<ApiResponse<VarietyMaster>?> GetVarietyByIdAsync(int id, string token, CancellationToken ct = default);
        Task<ApiResponse<object>?> UpdateVarietyAsync(VarietyMaster request, string token, CancellationToken ct = default);
    }
}
