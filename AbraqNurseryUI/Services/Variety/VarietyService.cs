using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Variety;
using AbraqNurseryUI.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace AbraqNurseryUI.Services.Variety
{
    #region Variety Service

    public class VarietyService : BaseApiClient, IVarietyService
    {
        #region Constructor

        public VarietyService(HttpClient httpClient, IOptions<ApiOptions> options)
            : base(httpClient, options)
        {
        }

        #endregion

        #region Public Methods

        #region Add Variety

        public async Task<ApiResponse<object>?> AddVarietyAsync(VarietyRequest request, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("AddTreeVariety");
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

        #region Get All Varieties

        public async Task<ApiResponse<List<VarietyMaster>>?> GetAllVarietiesAsync(string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("SiteMaster");
            var url = $"{endpoint}?type=13_";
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
            return await HandleResponseAsync<List<VarietyMaster>>(response, ct);
            #endregion
        }

        #endregion

        #region Get Variety By Id

        public async Task<ApiResponse<VarietyMaster>?> GetVarietyByIdAsync(int id, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("SiteMaster");
            var url = $"{endpoint}?type=14_{id}";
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
            return await HandleResponseAsync<VarietyMaster>(response, ct);
            #endregion
        }

        #endregion

        #region Update Variety

        public async Task<ApiResponse<object>?> UpdateVarietyAsync(VarietyMaster request, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("EditTreeVariety");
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
