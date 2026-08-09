using DejanClientApp.Models;

namespace DejanClientApp.Https
{
    public class OrderApiClient
    {
        private readonly HttpClient _httpClient;    
        public OrderApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }   

        public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/orders", request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<OrderResponse>();
        }   
    }
}
