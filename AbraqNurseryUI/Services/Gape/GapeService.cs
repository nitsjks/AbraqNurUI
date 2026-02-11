using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Gape;
using AbraqNurseryUI.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace AbraqNurseryUI.Services.Gape
{
    public class GapeService : BaseApiClient, IGapeService
    {
        public GapeService(HttpClient httpClient, IOptions<ApiOptions> options) : base(httpClient, options) { }

        public async Task<ApiResponse<object>?> AddGapeAsync(GapeRequest request, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("AddGapes");
            
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, endpoint);
            requestMessage.Content = JsonContent.Create(request);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<object>(response, ct);
        }

        public async Task<ApiResponse<List<GapeMaster>>?> GetAllGapesAsync(string token, int? lineId = null, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("SiteMaster");
            // API expects ?type=8_x for gapes (assuming based on pattern 1=sites, 4=patches, 6=lines)
            // The user didn't specify the list type, but usually it follows this sequence.
            // For now, let's use 8_1 as a default or wait for details if this fails.
            var typeParam = lineId.HasValue ? $"8_{lineId.Value}" : "8_1";
            var url = $"{endpoint}?type={typeParam}";

            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<List<GapeMaster>>(response, ct);
        }

        public async Task<ApiResponse<GapeMaster>?> GetGapeByIdAsync(int gapeId, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("SiteMaster");
            // Assuming type 9_x for single gape entry
            var url = $"{endpoint}?type=9_{gapeId}";

            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<GapeMaster>(response, ct);
        }

        public async Task<ApiResponse<object>?> UpdateGapeAsync(GapeRequest request, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("EditGaps");
            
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
