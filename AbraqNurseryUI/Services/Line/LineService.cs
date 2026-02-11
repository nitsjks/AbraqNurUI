using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Line;
using AbraqNurseryUI.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace AbraqNurseryUI.Services.Line
{
    public class LineService : BaseApiClient, ILineService
    {
        public LineService(HttpClient httpClient, IOptions<ApiOptions> options) : base(httpClient, options) { }

        public async Task<ApiResponse<object>?> AddLineAsync(LineRequest request, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("AddLines");
            
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, endpoint);
            requestMessage.Content = JsonContent.Create(request);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<object>(response, ct);
        }

        public async Task<ApiResponse<List<LineMaster>>?> GetAllLinesAsync(string token, int? patchId = null, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("SiteMaster");
            // API expects ?type=6_{patchId} for specific patch, or 6_1 for all lines
            var typeParam = patchId.HasValue ? $"6_{patchId.Value}" : "6_1";
            var url = $"{endpoint}?type={typeParam}";

            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<List<LineMaster>>(response, ct);
        }

        public async Task<ApiResponse<LineMaster>?> GetLineByIdAsync(int lineId, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("SiteMaster");
            // API expects ?type=7_{lineId} for specific line entry
            var url = $"{endpoint}?type=7_{lineId}";

            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<LineMaster>(response, ct);
        }

        public async Task<ApiResponse<object>?> UpdateLineAsync(LineRequest request, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("EditLines");
            
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, endpoint);
            requestMessage.Content = JsonContent.Create(request);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<object>(response, ct);
        }
    }
}
