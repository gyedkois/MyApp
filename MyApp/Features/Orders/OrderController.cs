using Microsoft.AspNetCore.Mvc;

namespace MyApp.Features.Orders
{
    [Route("api/orders")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        // GET: api/orders
        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = new[]
            {
                new { Id = 1, Customer = "John Doe", Total = 50.75 },
                new { Id = 2, Customer = "Jane Smith", Total = 89.25 }
            };
            return Ok(orders);
        }

        // GET: api/orders/1
        [HttpGet("{id}")]
        public IActionResult GetOrderById(int id)
        {
            return Ok(new { Id = id, Customer = $"Customer {id}", Total = 49.99 * id });
        }
    }
}
