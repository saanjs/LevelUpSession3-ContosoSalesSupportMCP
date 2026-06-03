using ModelContextProtocol.Server;

namespace ContosoSalesSupportMCP.Tools
{
    [McpServerToolType]
    public sealed class TestTools
    {
        [McpServerTool]
        public string Ping()
        {
            return "MCP Server Alive";
        }
    }
}