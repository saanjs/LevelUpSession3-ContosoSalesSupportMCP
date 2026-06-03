using ContosoSalesSupportMCP.Services;
using ContosoSalesSupportMCP.Tools;
using ModelContextProtocol.Server;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient<ApiService>();

builder.Services
    .AddMcpServer()
    .WithHttpTransport(options =>
    {
        options.Stateless = true;
    })
    .WithTools<CustomerTool>()
    .WithTools<TestTools>();

var app = builder.Build();

app.MapMcp("/mcp");

app.MapGet("/", () => "Server Running");

var endpointDataSource = app.Services.GetRequiredService<EndpointDataSource>();

Console.WriteLine("===== REGISTERED ENDPOINTS =====");

foreach (var endpoint in endpointDataSource.Endpoints)
{
    Console.WriteLine(endpoint.ToString());
}

app.Run();