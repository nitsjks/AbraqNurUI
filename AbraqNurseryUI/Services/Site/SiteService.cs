using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Site;
using AbraqNurseryUI.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace AbraqNurseryUI.Services.Site
{
    #region Site Service

    public class SiteService : BaseApiClient, ISiteService
    {
        #region Constructor

        public SiteService(HttpClient httpClient, IOptions<ApiOptions> options)
            : base(httpClient, options)
        {
        }

        #endregion

        #region Public Methods

        #region Add Site

        public async Task<ApiResponse<object>?> AddSiteAsync(SiteRequest request, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("AddSite");
            #endregion

            #region Request Setup
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, endpoint);
            requestMessage.Content = JsonContent.Create(request);

            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            #endregion

            #region Send Request
            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<object>(response, ct);
            #endregion
        }

        #endregion

        #region Get All Sites

        public async Task<ApiResponse<List<SiteMaster>>?> GetAllSitesAsync(string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("SiteMaster");
            var url = $"{endpoint}?type=1_";
            #endregion

            #region Request Setup
            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);

            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            #endregion

            #region Send Request
            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<List<SiteMaster>>(response, ct);
            #endregion
        }

        #endregion

        #region Get Site By Id

        public async Task<ApiResponse<SiteMaster>?> GetSiteByIdAsync(int siteId, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("SiteMaster");
            var url = $"{endpoint}?type=2_{siteId}";
            #endregion

            #region Request Setup
            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);

            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            #endregion

            #region Send Request
            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<SiteMaster>(response, ct);
            #endregion
        }

        #endregion

        #region Update Site

        public async Task<ApiResponse<object>?> UpdateSiteAsync(int siteId, SiteRequest request, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("EditSites");
            #endregion

            #region Build Request Body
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
            #endregion

            #region Request Setup
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, endpoint);
            requestMessage.Content = JsonContent.Create(updateRequest);

            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            #endregion

            #region Send Request
            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<object>(response, ct);
            #endregion
        }

        #endregion

        #region Delete Site (Soft Delete)

        public async Task<ApiResponse<object>?> DeleteSiteAsync(int siteId, string token, CancellationToken ct = default)
        {
            #region Get Existing Site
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
            #endregion

            #region Endpoint
            var endpoint = NormalizeEndpoint("EditSites");
            #endregion

            #region Build Delete Request Body
            var deleteRequest = new
            {
                siteID = siteId,
                siteName = site.SiteName,
                sLocation = site.SLocation,
                totalLandArea = site.TotalLandArea,
                siteInCharge = site.SiteInCharge,
                isActive = 0,
                remaks = site.Remaks
            };
            #endregion

            #region Request Setup
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, endpoint);
            requestMessage.Content = JsonContent.Create(deleteRequest);

            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            #endregion

            #region Send Request
            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<object>(response, ct);
            #endregion
        }

        #endregion

        #endregion
    }

    #endregion
}
