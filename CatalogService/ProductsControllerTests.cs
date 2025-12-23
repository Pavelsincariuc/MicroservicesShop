using Xunit;
using Microsoft.EntityFrameworkCore;
using CatalogService.Api.Data;      // <-- проверь namespace DbContext
using CatalogService.Api.Models;    // <-- проверь namespace Product
using CatalogService.Api.Controllers; // <-- проверь namespace Controller
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Tests
{
    public class ProductsControllerTests
    {
        private static CatalogDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<CatalogDbContext>()
                .UseInMemoryDatabase(databaseName: "CatalogTestDb")
                .Options;

            var ctx = new CatalogDbContext(options);

            // чтобы каждый раз не накапливалось
            ctx.Database.EnsureDeleted();
            ctx.Database.EnsureCreated();

            // seed
            ctx.Products.Add(new Product { Id = 1, Name = "Test Product", Price = 10 });
            ctx.SaveChanges();

            return ctx;
        }

        [Fact]
        public void GetAll_Returns_Ok_And_List()
        {
            // Arrange
            using var ctx = CreateContext();
            var controller = new ProductsController(ctx);

            // Act
            var result = controller.GetAll();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(ok.Value);
        }
    }
}

