using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Patch;
using AbraqNurseryUI.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace AbraqNurseryUI.Services.Patch
{
    public class PatchService : BaseApiClient, IPatchService
    {
        public PatchService(HttpClient httpClient, IOptions<ApiOptions> options) : base(httpClient, options) { }

        public async Task<ApiResponse<object>?> AddPatchAsync(PatchRequest request, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("AddPatches");
            
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, endpoint);
            requestMessage.Content = JsonContent.Create(request);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<object>(response, ct);
        }

        public async Task<ApiResponse<List<PatchMaster>>?> GetAllPatchesAsync(string token, int? siteId = null, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("SiteMaster");
            // API expects ?type=4_{siteId} for specific site, or 4_1 for all patches
            var typeParam = siteId.HasValue ? $"4_{siteId.Value}" : "4_1";
            var url = $"{endpoint}?type={typeParam}";

            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<List<PatchMaster>>(response, ct);
        }

        public async Task<ApiResponse<PatchMaster>?> GetPatchByIdAsync(int patchId, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("SiteMaster");
            // API expects ?type=5_{patchId} for specific patch entry
            var url = $"{endpoint}?type=5_{patchId}";

            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<PatchMaster>(response, ct);
        }

        public async Task<ApiResponse<object>?> UpdatePatchAsync(PatchRequest request, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("EditPatches");
            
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
