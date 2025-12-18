using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using PaymentService.Api.Controllers;
using PaymentService.Api.Data;
using PaymentService.Api.Models;
using Xunit;

namespace OnlineShop.Tests
{
    public class PaymentServiceTests
    {
        private PaymentsDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<PaymentsDbContext>()
                .UseInMemoryDatabase("PaymentsTestDb")
                .Options;

            return new PaymentsDbContext(options);
        }

        [Fact]
        public async Task Process_Returns_Ok_WithResult()
        {
            // Arrange
            using var db = CreateContext();

            // мок логгера, чтобы ничего не падало
            var loggerMock = new Mock<ILogger<PaymentsController>>();

            var controller = new PaymentsController(db, loggerMock.Object);

            var request = new PaymentRequestDto
            {
                UserId = "test-user",
                Amount = 123.45m,
                PaymentMethod = "Card"
            };

            // Act
            var actionResult = await controller.Process(request);

            // Assert
            var result = Assert.IsType<ActionResult<PaymentResultDto>>(actionResult);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var body = Assert.IsType<PaymentResultDto>(ok.Value);

            Assert.True(body.Success);
            Assert.False(string.IsNullOrEmpty(body.TransactionId));
        }
    }
}
