using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Site;

namespace AbraqNurseryUI.Services.Site
{
    public interface ISiteService
    {
        Task<ApiResponse<object>?> AddSiteAsync(SiteRequest request, string token, CancellationToken ct = default);
        Task<ApiResponse<List<SiteMaster>>?> GetAllSitesAsync(string token, CancellationToken ct = default);
        Task<ApiResponse<SiteMaster>?> GetSiteByIdAsync(int siteId, string token, CancellationToken ct = default);
        Task<ApiResponse<object>?> UpdateSiteAsync(int siteId, SiteRequest request, string token, CancellationToken ct = default);
        Task<ApiResponse<object>?> DeleteSiteAsync(int siteId, string token, CancellationToken ct = default);
    }
}
