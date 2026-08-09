using DejanClientApp.Models;
using DejanClientApp.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DejanClientApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(
            [FromBody] CreateOrderRequest request)
        {
            var response = await _orderService.CreateOrderAsync(request);

            if (response == null)
            {
                return BadRequest("Failed to create order.");
            }

            return Ok(response);
        }
    }
}
