namespace ContosoSalesSupportMCP.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetData(string id)
        {
            var url =
                $"https://contososalesticketwebapi20260601160727-h5h0brc6gfhfcpby.canadacentral-01.azurewebsites.net/api/tickets/{id}";

            Console.WriteLine($"Calling API: {url}");

            var response = await _httpClient.GetAsync(url);

            Console.WriteLine($"Status: {response.StatusCode}");

            var body = await response.Content.ReadAsStringAsync();

            Console.WriteLine(body);

            response.EnsureSuccessStatusCode();

            return body;
        }
    }
}
