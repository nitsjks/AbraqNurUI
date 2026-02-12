using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Line;
using AbraqNurseryUI.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace AbraqNurseryUI.Services.Line
{
    #region Line Service

    public class LineService : BaseApiClient, ILineService
    {
        #region Constructor

        public LineService(HttpClient httpClient, IOptions<ApiOptions> options)
            : base(httpClient, options)
        {
        }

        #endregion

        #region Public Methods

        #region Add Line

        public async Task<ApiResponse<object>?> AddLineAsync(LineRequest request, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("AddLines");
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

        #region Get All Lines

        public async Task<ApiResponse<List<LineMaster>>?> GetAllLinesAsync(string token, int? patchId = null, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("SiteMaster");
            var typeParam = patchId.HasValue ? $"6_{patchId.Value}" : "6_1";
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
            return await HandleResponseAsync<List<LineMaster>>(response, ct);
            #endregion
        }

        #endregion

        #region Get Line By Id

        public async Task<ApiResponse<LineMaster>?> GetLineByIdAsync(int lineId, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("SiteMaster");
            var url = $"{endpoint}?type=7_{lineId}";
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
            return await HandleResponseAsync<LineMaster>(response, ct);
            #endregion
        }

        #endregion

        #region Update Line

        public async Task<ApiResponse<object>?> UpdateLineAsync(LineRequest request, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("EditLines");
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

        #endregion
    }

    #endregion
}
