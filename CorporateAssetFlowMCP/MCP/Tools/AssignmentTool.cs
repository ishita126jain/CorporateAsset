using CorporateAssetFlow.DTO.VM;
using Microsoft.Extensions.Configuration;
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
    /// Client for assignment-related backend APIs.
    /// Uses HttpClient injected by DI. Base URL is configurable via HttpClient.BaseAddress or configuration key "AssetApi:BaseUrl".
    /// Methods return response body as string and throw HttpRequestException on non-success.
    /// </summary>
    [McpServerToolType]
    public class AssignmentTool
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public AssignmentTool(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

            if (_httpClient.BaseAddress != null)
            {
                _baseUrl = _httpClient.BaseAddress.ToString();
            }
            else
            {
                var configured = configuration?["AssetApi:BaseUrl"] ?? configuration?["AssetApiBaseUrl"];
                if (string.IsNullOrWhiteSpace(configured))
                {
                    throw new ArgumentException("Base URL for Asset API is not configured. Set HttpClient.BaseAddress or configuration key 'AssetApi:BaseUrl'.");
                }

                _baseUrl = configured.EndsWith("/") ? configured : configured + "/";
                _httpClient.BaseAddress = new Uri(_baseUrl);
            }
        }

        public async Task<string> GetAssignmentDetails(int pageSize, int pageNumber)
        {
            var relative = $"GetAssignmentDetails?pageSize={pageSize}&pageNumber={pageNumber}";
            using var response = await _httpClient.GetAsync(relative).ConfigureAwait(false);
            return await ReadResponseAsStringAsync(response).ConfigureAwait(false);
        }

        public async Task<string> AssignAsset(AssignAssetRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var json = JsonSerializer.Serialize(request);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync("AssignAsset", content).ConfigureAwait(false);
            return await ReadResponseAsStringAsync(response).ConfigureAwait(false);
        }

        public async Task<string> ReturnAsset(ReturnAssetRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var json = JsonSerializer.Serialize(request);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync("ReturnAsset", content).ConfigureAwait(false);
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

        // 🔥 MCP TOOL METHODS (CLAUDE USES THESE)

        // GET
        [McpServerTool(Name = "get_assignments", Title = "Gets a paginated list of all asset assignments showing which employee has which asset, assignment date, and return status.")]
        public async Task<string> GetAssignments(
            [Description("Number of records to return per page.")] int pageSize,
            [Description("Page number to retrieve, starting from 1.")] int pageNumber)
        {
            return await GetAssignmentDetails(pageSize, pageNumber);
        }

        [McpServerTool(Name = "assign_asset", Title = "Assigns a specific asset to an employee. Creates an assignment record linking the asset serial number to the employee code.")]
        public async Task<string> AssignAssetToEmployee(
            [Description("Assignment details including serialNumber of the asset and employeeCode of the employee to assign it to, plus assignment date.")] AssignAssetRequest request)
        {
            return await AssignAsset(request);
        }

        [McpServerTool(Name = "return_asset", Title = "Records the return of a previously assigned asset from an employee. Marks the assignment as returned with the return date.")]
        public async Task<string> ReturnAssignedAsset(
            [Description("Return details including serialNumber of the asset being returned and the returnDate.")] ReturnAssetRequest request)
        {
            return await ReturnAsset(request);
        }
    }

}

