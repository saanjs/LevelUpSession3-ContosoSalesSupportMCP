using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Net.Http.Json;
using ContosoSalesSupportMCP.Models;

namespace ContosoSalesSupportMCP.Tools
{
    [McpServerToolType]
    public static class TicketTools
    {
        [McpServerTool]
        [Description("Gets support ticket status")]
        public static async Task<TicketStatusResponse?>
            GetTicketStatus(
                string ticketId)
        {
            using var client = new HttpClient();

            return await client.GetFromJsonAsync<TicketStatusResponse>(
                $"https://contososalesticketwebapi20260601160727-h5h0brc6gfhfcpby.canadacentral-01.azurewebsites.net/api/tickets/{ticketId}");
        }
    }
}