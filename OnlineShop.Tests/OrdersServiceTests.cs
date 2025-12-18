using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OrdersService.Api.Data;
using OrdersService.Api.Models;
using Xunit;

namespace OnlineShop.Tests
{
    public class OrdersServiceTests
    {
        private OrdersDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<OrdersDbContext>()
                .UseInMemoryDatabase("OrdersTestDb")
                .Options;

            return new OrdersDbContext(options);
        }

        [Fact]
        public async Task Can_Add_Order_To_DbContext()
        {
            // Arrange
            using var ctx = CreateContext();

            // ВАЖНО: заполняем хотя бы UserId, чтобы EF не ругался
            var order = new Order
            {
                UserId = "test-user"
            };

            // Act
            ctx.Orders.Add(order);
            await ctx.SaveChangesAsync();

            // Assert
            var count = await ctx.Orders.CountAsync();
            Assert.Equal(1, count);
        }
    }
}
