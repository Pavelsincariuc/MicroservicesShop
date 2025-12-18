using CatalogService.Api.Controllers;
using CatalogService.Api.Data;
using CatalogService.Api.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace OnlineShop.Tests
{
    public class CatalogServiceTests
    {
        [Fact]
        public async Task GetAll_Returns_ActionResult()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<CatalogDbContext>()
                .UseInMemoryDatabase("TestDb")
                .Options;

            using var ctx = new CatalogDbContext(options);

            var controller = new ProductsController(ctx);

            // Act
            var result = await controller.GetAll();

            // Assert: просто убеждаемся, что метод отработал и вернул результат
            Assert.NotNull(result);
        }
    }
}
