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
    /// Client for employee-related backend APIs.
    /// Uses HttpClient injected by DI. Base URL is configurable via HttpClient.BaseAddress or configuration key "AssetApi:BaseUrl".
    /// Methods return response body as string and throw HttpRequestException on non-success.
    /// </summary>
    [McpServerToolType]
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
        [McpServerTool(Name = "get_employees", Title = "Gets a paginated list of all employees including their employee code, name, department, and contact details.")]
        public async Task<string> GetEmployees(
            [Description("Number of records to return per page.")] int pageSize,
            [Description("Page number to retrieve, starting from 1.")] int pageNumber)
        {
            return await GetEmployeeDetail(pageSize, pageNumber);
        }

        [McpServerTool(Name = "get_employee_names", Title = "Returns a dropdown list of all employee names and codes, useful for lookups and assignment forms.")]
        public async Task<string> GetEmployeeNames()
        {
            return await GetEmployeeName();
        }

        [McpServerTool(Name = "create_employee", Title = "Adds a new employee record to the system. Requires employee name, code, department, and contact info.")]
        public async Task<string> CreateEmployee(
            [Description("Full employee details to create. Includes fields: employeeCode, employeeName, department, email, phone, etc.")] AddEmployeeRequest request)
        {
            return await AddEmployee(request);
        }

        [McpServerTool(Name = "update_employee", Title = "Updates an existing employee's details using their employee code as the identifier.")]
        public async Task<string> UpdateEmployeeDetails(
            [Description("Updated employee details. Must include the existing employeeCode to identify which record to update.")] UpdateEmployeeRequest request)
        {
            return await UpdateEmployee(request);
        }

        [McpServerTool(Name = "delete_employee", Title = "Permanently deletes an employee record from the system using their employee code.")]
        public async Task<string> DeleteEmployeeByCode(
            [Description("The unique employee code of the employee to delete.")] string employeeCode)
        {
            return await DeleteEmployee(employeeCode);
        }
    }
}
