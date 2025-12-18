using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using UserService.Api.Controllers;
using UserService.Api.Data;
using UserService.Api.Models;
using Xunit;

namespace OnlineShop.Tests
{
    public class UserServiceTests
    {
        private UserDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<UserDbContext>()
                .UseInMemoryDatabase("UsersTestDb")
                .Options;

            return new UserDbContext(options);
        }

        private IConfiguration CreateConfig()
        {
            var data = new Dictionary<string, string?>
            {
                ["JwtSecret"] = "SUPER_SECRET_TEST_KEY_1234567890"
            };

            return new ConfigurationBuilder()
                .AddInMemoryCollection(data)
                .Build();
        }

        [Fact]
        public async Task Register_Then_Login_Returns_Token()
        {
            using var ctx = CreateContext();
            var config = CreateConfig();

            var controller = new AuthController(ctx, config);

            var email = "test@test.com";
            var password = "Password123";

            // REGISTER
            var regResult = await controller.Register(new RegisterDto
            {
                Email = email,
                Password = password
            });

            Assert.IsType<OkObjectResult>(regResult);

            // LOGIN
            var loginAction = await controller.Login(new LoginDto
            {
                Email = email,
                Password = password
            });

            // Обрабатываем оба варианта:
            // 1) return Ok(authResponse);
            // 2) return authResponse;
            AuthResponseDto auth = null!;

            if (loginAction.Result is OkObjectResult ok && ok.Value is AuthResponseDto dto)
            {
                auth = dto;
            }
            else if (loginAction.Value is AuthResponseDto direct)
            {
                auth = direct;
            }

            Assert.NotNull(auth);
            Assert.False(string.IsNullOrEmpty(auth.Token));
        }
    }
}
