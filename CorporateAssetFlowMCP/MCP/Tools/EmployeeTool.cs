using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CorporateAssetFlow.DTO.VM;
using Microsoft.Extensions.Configuration;

namespace CorporateAssetFlowMCP.MCP.Tools
{
    /// <summary>
    /// Client for employee-related backend APIs.
    /// Uses HttpClient injected by DI. Base URL is configurable via HttpClient.BaseAddress or configuration key "AssetApi:BaseUrl".
    /// Methods return response body as string and throw HttpRequestException on non-success.
    /// </summary>
    public class EmployeeTool
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public EmployeeTool(HttpClient httpClient, IConfiguration configuration)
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

        public async Task<string> GetEmployeeDetail(int pageSize, int pageNumber)
        {
            var relative = $"GetEmployeeDetail?pageSize={pageSize}&pageNumber={pageNumber}";
            using var response = await _httpClient.GetAsync(relative).ConfigureAwait(false);
            return await ReadResponseAsStringAsync(response).ConfigureAwait(false);
        }

        public async Task<string> AddEmployee(AddEmployeeRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var json = JsonSerializer.Serialize(request);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync("AddEmployee", content).ConfigureAwait(false);
            return await ReadResponseAsStringAsync(response).ConfigureAwait(false);
        }

        public async Task<string> UpdateEmployee(UpdateEmployeeRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var json = JsonSerializer.Serialize(request);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await _httpClient.PutAsync("UpdateEmployee", content).ConfigureAwait(false);
            return await ReadResponseAsStringAsync(response).ConfigureAwait(false);
        }

        public async Task<string> DeleteEmployee(string employeeCode)
        {
            if (string.IsNullOrWhiteSpace(employeeCode)) throw new ArgumentNullException(nameof(employeeCode));

            var relative = $"DeleteEmployee?employeeCode={Uri.EscapeDataString(employeeCode)}";
            using var response = await _httpClient.DeleteAsync(relative).ConfigureAwait(false);
            return await ReadResponseAsStringAsync(response).ConfigureAwait(false);
        }

        public async Task<string> GetEmployeeName()
        {
            using var response = await _httpClient.GetAsync("GetEmployeeName").ConfigureAwait(false);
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
        public async Task<string> GetEmployeeDetailTool(int pageSize, int pageNumber)
        {
            return await GetEmployeeDetail(pageSize, pageNumber);
        }

        public async Task<string> GetEmployeeNameTool()
        {
            return await GetEmployeeName();
        }

        // POST (FULL DTO SUPPORT)
        public async Task<string> AddEmployeeTool(AddEmployeeRequest request)
        {
            return await AddEmployee(request);
        }

        // PUT (FULL DTO SUPPORT)
        public async Task<string> UpdateEmployeeTool(UpdateEmployeeRequest request)
        {
            return await UpdateEmployee(request);
        }

        // DELETE
        public async Task<string> DeleteEmployeeTool(string employeeCode)
        {
            return await DeleteEmployee(employeeCode);
        }
    }
}
