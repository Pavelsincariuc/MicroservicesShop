using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrdersService.Api.Data;
using OrdersService.Api.Models;

namespace OrdersService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrdersDbContext _context;

        public OrdersController(OrdersDbContext context)
        {
            _context = context;
        }

        // POST api/orders/checkout/{userId}
        [HttpPost("checkout/{userId}")]
        public async Task<ActionResult<Order>> Checkout(string userId)
        {
            var cart = await _context.CartItems
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (!cart.Any())
                return BadRequest("Cart is empty");

            var order = new Order
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                Items = cart.Select(c => new OrderItem
                {
                    ProductId = c.ProductId,
                    ProductName = c.ProductName,
                    UnitPrice = c.UnitPrice,
                    Quantity = c.Quantity
                }).ToList(),
                TotalAmount = cart.Sum(c => c.UnitPrice * c.Quantity)
            };

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(cart);
            await _context.SaveChangesAsync();

            return Ok(order);
        }

        // GET api/orders/history/{userId}
        [HttpGet("history/{userId}")]
        public async Task<IEnumerable<Order>> GetHistory(string userId)
        {
            return await _context.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        // GET api/orders/statistics?from=2025-01-01&to=2025-12-31
        [HttpGet("statistics")]
        public async Task<OrdersStatisticsDto> GetStatistics([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var query = _context.Orders.AsQueryable();

            if (from.HasValue)
                query = query.Where(o => o.CreatedAt >= from.Value);

            if (to.HasValue)
                query = query.Where(o => o.CreatedAt <= to.Value);

            var count = await query.CountAsync();
            var total = await query.SumAsync(o => o.TotalAmount);

            return new OrdersStatisticsDto
            {
                OrdersCount = count,
                TotalAmount = total
            };
        }
    }
}

