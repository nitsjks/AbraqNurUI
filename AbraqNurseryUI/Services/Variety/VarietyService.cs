using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Variety;
using AbraqNurseryUI.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace AbraqNurseryUI.Services.Variety
{
    public class VarietyService : BaseApiClient, IVarietyService
    {
        public VarietyService(HttpClient httpClient, IOptions<ApiOptions> options) : base(httpClient, options) { }

        public async Task<ApiResponse<object>?> AddVarietyAsync(VarietyRequest request, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("AddTreeVariety");
            
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, endpoint);
            requestMessage.Content = JsonContent.Create(request);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<object>(response, ct);
        }

        public async Task<ApiResponse<List<VarietyMaster>>?> GetAllVarietiesAsync(string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("SiteMaster");
            // API expects ?type=13_ for tree varieties
            var url = $"{endpoint}?type=13_";

            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<List<VarietyMaster>>(response, ct);
        }

        public async Task<ApiResponse<VarietyMaster>?> GetVarietyByIdAsync(int id, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("SiteMaster");
            // API expects ?type=14_{id}
            var url = $"{endpoint}?type=14_{id}";

            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
            
            if (!string.IsNullOrWhiteSpace(token))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await HttpClient.SendAsync(requestMessage, ct);
            return await HandleResponseAsync<VarietyMaster>(response, ct);
        }

        public async Task<ApiResponse<object>?> UpdateVarietyAsync(VarietyMaster request, string token, CancellationToken ct = default)
        {
            var endpoint = NormalizeEndpoint("EditTreeVariety");
            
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
