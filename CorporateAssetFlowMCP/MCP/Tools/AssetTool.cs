using Azure.Core;
using CorporateAssetFlow.DTO.VM;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using System;
using System.ComponentModel;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace CorporateAssetFlowMCP.MCP.Tools
{
    /// <summary>
    /// Helper client to call Asset backend APIs.
    /// Uses HttpClient injected by DI. Base URL is configurable via HttpClient.BaseAddress or configuration key "AssetApi:BaseUrl".
    /// All methods return API response body as string. Exceptions are thrown on non-success status codes.
    /// </summary>

    [McpServerToolType]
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

        public async Task<string> AddAssetType(AssetTypeRQ assetType)
        {
            if (assetType == null) throw new ArgumentNullException(nameof(assetType));

            var json = JsonSerializer.Serialize(assetType, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var response = await _httpClient.PostAsync("AddAssetType", content).ConfigureAwait(false);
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
        [McpServerTool(Name = "get_assets", Title = "Gets a paginated list of all corporate assets including details like serial number, asset type, and assigned employee.")]
        public async Task<string> GetAsset(
            [Description("Number of records to return per page.")] int pageSize,
            [Description("Page number to retrieve, starting from 1.")] int pageNumber)
        {
            return await GetAssetList(pageSize, pageNumber);
        }

        [McpServerTool(Name = "get_asset_count", Title = "Returns the total count of all assets registered in the system.")]
        public async Task<string> GetAssetCountSummary()
        {
            return await GetAssetCount();
        }

        [McpServerTool(Name = "get_asset_type_count", Title = "Returns the count of assets grouped by asset type (e.g. Laptop, Mobile, etc.).")]
        public async Task<string> GetAssetTypeSummary()
        {
            return await GetAssetTypeCount();
        }

        [McpServerTool(Name = "get_asset_names", Title = "Returns a dropdown list of all asset names available in the system.")]
        public async Task<string> GetAssetNames()
        {
            return await GetAssetName();
        }

        [McpServerTool(Name = "get_asset_types", Title = "Returns a lookup list of all asset types (e.g. Laptop, Mobile, Tablet) available in the system.")]
        public async Task<string> GetAssetTypes()
        {
            return await GetLkpAssetType();
        }

        [McpServerTool(Name = "create_asset", Title = "Adds a new asset to the system. Requires asset name, type, serial number, and other details.")]
        public async Task<string> CreateAsset(
            [Description("Full asset details to create. Includes fields: assetName, assetTypeId, serialNumber, purchaseDate, warrantyExpiry, etc.")] AddAssetRequest request)
        {
            return await AddAsset(request);
        }

        [McpServerTool(Name = "update_asset", Title = "Updates an existing asset's details using its serial number as the identifier.")]
        public async Task<string> UpdateAssetDetails(
            [Description("Updated asset details. Must include the existing serialNumber to identify which asset to update.")] UpdateAssetRequest request)
        {
            return await UpdateAsset(request);
        }

        [McpServerTool(Name = "delete_asset", Title = "Permanently deletes an asset from the system using its serial number.")]
        public async Task<string> DeleteAssetBySerial(
            [Description("The unique serial number of the asset to delete.")] string serialNumber)
        {
            return await DeleteAsset(serialNumber);
        }

        [McpServerTool(Name = "create_asset_type", Title = "Adds a new asset type to the system (e.g. Monitor, Printer, etc.).")]
        public async Task<string> CreateAssetType(
            [Description("Details of the new asset type to add.")] AssetTypeRQ assetType)
        {
            return await AddAssetType(assetType);
        }
    }
}

