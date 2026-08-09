using DejanClientApp.Models;

namespace DejanClientApp.Service
{
    public interface IOrderService
    {
        Task<OrderResponse?> CreateOrderAsync(CreateOrderRequest request);
    }
}
