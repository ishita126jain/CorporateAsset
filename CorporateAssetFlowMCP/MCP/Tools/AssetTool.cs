using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CorporateAssetFlow.DTO.VM;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol.Server;

namespace CorporateAssetFlowMCP.MCP.Tools
{
    /// <summary>
    /// Helper client to call Asset backend APIs.
    /// Uses HttpClient injected by DI. Base URL is configurable via HttpClient.BaseAddress or configuration key "AssetApi:BaseUrl".
    /// All methods return API response body as string. Exceptions are thrown on non-success status codes.
    /// </summary>

    public class AssetTool
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public AssetTool(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

            // Prefer HttpClient.BaseAddress if configured by the caller (recommended when registering typed client).
            if (_httpClient.BaseAddress != null)
            {
                _baseUrl = _httpClient.BaseAddress.ToString();
            }
            else
            {
                // Fallback to configuration key "AssetApi:BaseUrl".
                var configured = configuration?["AssetApi:BaseUrl"] ?? configuration?["AssetApiBaseUrl"];
                if (string.IsNullOrWhiteSpace(configured))
                {
                    throw new ArgumentException("Base URL for Asset API is not configured. Set HttpClient.BaseAddress or configuration key 'AssetApi:BaseUrl'.");
                }

                // Ensure trailing slash for relative URIs.
                _baseUrl = configured.EndsWith("/") ? configured : configured + "/";
                _httpClient.BaseAddress = new Uri(_baseUrl);
            }
        }

        public async Task<string> GetAssetList(int pageSize, int pageNumber)
        {
            var relative = $"GetAssetList?pageSize={pageSize}&pageNumber={pageNumber}";

            using var response = await _httpClient.GetAsync(relative).ConfigureAwait(false);
            return await ReadResponseAsStringAsync(response).ConfigureAwait(false);
        }

        public async Task<string> AddAsset(AddAssetRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var json = JsonSerializer.Serialize(request, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var response = await _httpClient.PostAsync("AddAsset", content).ConfigureAwait(false);
            return await ReadResponseAsStringAsync(response).ConfigureAwait(false);
        }

        public async Task<string> UpdateAsset(UpdateAssetRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var json = JsonSerializer.Serialize(request, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var response = await _httpClient.PutAsync("UpdateAsset", content).ConfigureAwait(false);
            return await ReadResponseAsStringAsync(response).ConfigureAwait(false);
        }

        public async Task<string> DeleteAsset(string serialNumber)
        {
            if (string.IsNullOrWhiteSpace(serialNumber)) throw new ArgumentNullException(nameof(serialNumber));

            var relative = $"DeleteAsset?serialNumber={Uri.EscapeDataString(serialNumber)}";
            using var response = await _httpClient.DeleteAsync(relative).ConfigureAwait(false);
            return await ReadResponseAsStringAsync(response).ConfigureAwait(false);
        }

        public async Task<string> GetAssetCount()
        {
            using var response = await _httpClient.GetAsync("GetAssetCount").ConfigureAwait(false);
            return await ReadResponseAsStringAsync(response).ConfigureAwait(false);
        }

        public async Task<string> GetAssetTypeCount()
        {
            using var response = await _httpClient.GetAsync("GetAssetTypeCount").ConfigureAwait(false);
            return await ReadResponseAsStringAsync(response).ConfigureAwait(false);
        }

        // New dropdown APIs
        public async Task<string> GetLkpAssetType()
        {
            using var response = await _httpClient.GetAsync("GetLkpAssetType").ConfigureAwait(false);
            return await ReadResponseAsStringAsync(response).ConfigureAwait(false);
        }

        public async Task<string> GetAssetName()
        {
            using var response = await _httpClient.GetAsync("GetAssetName").ConfigureAwait(false);
            return await ReadResponseAsStringAsync(response).ConfigureAwait(false);
        }

        private static async Task<string> ReadResponseAsStringAsync(HttpResponseMessage response)
        {
            if (response == null) throw new ArgumentNullException(nameof(response));

            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                var message = $"Request failed with status {(int)response.StatusCode} ({response.ReasonPhrase}). Response: {body}";
                throw new HttpRequestException(message);
            }

            return body;
        }

        // 🔥 MCP TOOL METHODS(CLAUDE USES THESE)

        // GET
        public async Task<string> GetAssetListTool(int pageSize, int pageNumber)
        {
            return await GetAssetList(pageSize, pageNumber);
        }

        public async Task<string> GetAssetCountTool()
        {
            return await GetAssetCount();
        }

        public async Task<string> GetAssetTypeCountTool()
        {
            return await GetAssetTypeCount();
        }

        public async Task<string> GetAssetNameTool()
        {
            return await GetAssetName();
        }

        public async Task<string> GetAssetTypeTool()
        {
            return await GetLkpAssetType();
        }

        // POST (FULL DTO SUPPORTED)
        public async Task<string> AddAssetTool(AddAssetRequest request)
        {
            return await AddAsset(request);
        }

        // PUT (FULL DTO SUPPORTED)
        public async Task<string> UpdateAssetTool(UpdateAssetRequest request)
        {
            return await UpdateAsset(request);
        }

        // DELETE
        public async Task<string> DeleteAssetTool(string serialNumber)
        {
            return await DeleteAsset(serialNumber);
        }
    }
}
