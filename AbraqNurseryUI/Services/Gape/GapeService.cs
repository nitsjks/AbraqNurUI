using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Gape;
using AbraqNurseryUI.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace AbraqNurseryUI.Services.Gape
{
    #region Gape Service

    public class GapeService : BaseApiClient, IGapeService
    {
        #region Constructor

        public GapeService(HttpClient httpClient, IOptions<ApiOptions> options)
            : base(httpClient, options)
        {
        }

        #endregion

        #region Public Methods

        #region Add Gape

        public async Task<ApiResponse<object>?> AddGapeAsync(GapeRequest request, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("AddGapes");
            #endregion

            #region Request Setup
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = JsonContent.Create(request)
            };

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

        #region Get All Gapes

        public async Task<ApiResponse<List<GapeMaster>>?> GetAllGapesAsync(string token, int? lineId = null, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("SiteMaster");
            var typeParam = lineId.HasValue ? $"8_{lineId.Value}" : "8_1";
            var url = $"{endpoint}?type={typeParam}";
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
            return await HandleResponseAsync<List<GapeMaster>>(response, ct);
            #endregion
        }

        #endregion

        #region Get Gape By Id

        public async Task<ApiResponse<GapeMaster>?> GetGapeByIdAsync(int gapeId, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("SiteMaster");
            var url = $"{endpoint}?type=9_{gapeId}";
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
            return await HandleResponseAsync<GapeMaster>(response, ct);
            #endregion
        }

        #endregion

        #region Update Gape

        public async Task<ApiResponse<object>?> UpdateGapeAsync(GapeRequest request, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("EditGaps");
            #endregion

            #region Request Setup
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = JsonContent.Create(request)
            };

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
