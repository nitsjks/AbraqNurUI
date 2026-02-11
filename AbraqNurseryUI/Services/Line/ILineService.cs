using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Line;

namespace AbraqNurseryUI.Services.Line
{
    public interface ILineService
    {
        Task<ApiResponse<object>?> AddLineAsync(LineRequest request, string token, CancellationToken ct = default);
        Task<ApiResponse<List<LineMaster>>?> GetAllLinesAsync(string token, int? patchId = null, CancellationToken ct = default);
        Task<ApiResponse<LineMaster>?> GetLineByIdAsync(int lineId, string token, CancellationToken ct = default);
        Task<ApiResponse<object>?> UpdateLineAsync(LineRequest request, string token, CancellationToken ct = default);
    }
}
