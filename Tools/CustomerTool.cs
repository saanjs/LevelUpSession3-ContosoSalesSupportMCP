using ContosoSalesSupportMCP.Models;
using ContosoSalesSupportMCP.Services;
using ModelContextProtocol.Server;

namespace ContosoSalesSupportMCP.Tools
{
    [McpServerToolType]
    public sealed class CustomerTool
    {
        private readonly ApiService _apiService;

        public CustomerTool(ApiService apiService)
        {
            _apiService = apiService;
        }

        [McpServerTool]
        public async Task<string> GetCustomerTicketStatus(
    string customerId)
        {
            Console.WriteLine($"Tool called: {customerId}");

            var result = await _apiService.GetData(customerId);

            Console.WriteLine(result);

            return result;
        }
    }
}