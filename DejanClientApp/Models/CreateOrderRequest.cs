namespace DejanClientApp.Models
{
    public class CreateOrderRequest
    {
        public Guid CustomerId { get; set; }

        public List<OrderItemDto> Items { get; set; } 
    }
}
