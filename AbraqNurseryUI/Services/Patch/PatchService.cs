using AbraqNurseryUI.Models;
using AbraqNurseryUI.Models.Patch;
using AbraqNurseryUI.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace AbraqNurseryUI.Services.Patch
{
    #region Patch Service

    public class PatchService : BaseApiClient, IPatchService
    {
        #region Constructor

        public PatchService(HttpClient httpClient, IOptions<ApiOptions> options)
            : base(httpClient, options)
        {
        }

        #endregion

        #region Public Methods

        #region Add Patch

        public async Task<ApiResponse<object>?> AddPatchAsync(PatchRequest request, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("AddPatches");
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

        #region Get All Patches

        public async Task<ApiResponse<List<PatchMaster>>?> GetAllPatchesAsync(string token, int? siteId = null, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("SiteMaster");
            var typeParam = siteId.HasValue ? $"4_{siteId.Value}" : "4_1";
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
            return await HandleResponseAsync<List<PatchMaster>>(response, ct);
            #endregion
        }

        #endregion

        #region Get Patch By Id

        public async Task<ApiResponse<PatchMaster>?> GetPatchByIdAsync(int patchId, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("SiteMaster");
            var url = $"{endpoint}?type=5_{patchId}";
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
            return await HandleResponseAsync<PatchMaster>(response, ct);
            #endregion
        }

        #endregion

        #region Update Patch

        public async Task<ApiResponse<object>?> UpdatePatchAsync(PatchRequest request, string token, CancellationToken ct = default)
        {
            #region Endpoint
            var endpoint = NormalizeEndpoint("EditPatches");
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
