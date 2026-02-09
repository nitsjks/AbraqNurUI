using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Site;
using AbraqNurseryUI.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace AbraqNurseryUI.Services.Site
{
    public class SiteService : BaseApiClient, ISiteService
    {
        public SiteService(HttpClient httpClient, IOptions<ApiOptions> options) : base(httpClient, options) { }

        public async Task<ApiResponse<object>?> AddSiteAsync(SiteRequest request, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("AddSite");
            
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, endpoint);
            requestMessage.Content = JsonContent.Create(request);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<object>(response, ct);
        }

        public async Task<ApiResponse<List<SiteMaster>>?> GetAllSitesAsync(string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("SiteMaster");
            // API expects ?type=1_
            var url = $"{endpoint}?type=1_";

            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<List<SiteMaster>>(response, ct);
        }

        public async Task<ApiResponse<SiteMaster>?> GetSiteByIdAsync(int siteId, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("SiteMaster");
            // API expects ?type=2_{siteId}
            var url = $"{endpoint}?type=2_{siteId}";

            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<SiteMaster>(response, ct);
        }

        public async Task<ApiResponse<object>?> UpdateSiteAsync(int siteId, SiteRequest request, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("EditSites");
            
            // Create the request body with siteID included
            var updateRequest = new
            {
                siteID = siteId,
                siteName = request.SiteName,
                sLocation = request.SLocation,
                totalLandArea = request.TotalLandArea,
                siteInCharge = request.SiteInCharge,
                isActive = request.IsActive,
                remaks = request.Remaks
            };
            
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, endpoint);
            requestMessage.Content = JsonContent.Create(updateRequest);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<object>(response, ct);
        }

        public async Task<ApiResponse<object>?> DeleteSiteAsync(int siteId, string token, CancellationToken ct = default)
        {
            // First, get the site details to preserve other fields
            var siteResponse = await GetSiteByIdAsync(siteId, token, ct);
            
            if (siteResponse?.IsSuccess != true || siteResponse.ResponseData == null)
            {
                return new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = "Failed to retrieve site details for deletion."
                };
            }

            var site = siteResponse.ResponseData;
            var endpoint = NormalizeEndpoint("EditSites");
            
            // Create the request body with isActive set to 0 (soft delete)
            var deleteRequest = new
            {
                siteID = siteId,
                siteName = site.SiteName,
                sLocation = site.SLocation,
                totalLandArea = site.TotalLandArea,
                siteInCharge = site.SiteInCharge,
                isActive = 0,  // Set to inactive
                remaks = site.Remaks
            };
            
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, endpoint);
            requestMessage.Content = JsonContent.Create(deleteRequest);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<object>(response, ct);
        }
    }
}
