using DejanClientApp.Https;
using DejanClientApp.Models;

namespace DejanClientApp.Service
{
    public class OrderService : IOrderService
    {
        private readonly OrderApiClient _orderApiClient;

        public OrderService(OrderApiClient orderApiClient)
        {
            _orderApiClient = orderApiClient;
        }

        public async Task<OrderResponse?> CreateOrderAsync(
            CreateOrderRequest request)
        {
            return await _orderApiClient.CreateOrderAsync(request);
        }
    }
}
