using NotificationService.Api;
using NotificationService.Api.Controllers;
using NotificationService.Api.Data;
using NotificationService.Api.Models;
using Xunit;

namespace OnlineShop.Tests
{
    public class NotificationServiceTests
    {
        [Fact]
        public void Send_Adds_Notification_To_Store()
        {
            // очистим статическое хранилище перед тестом
            NotificationsStore.Notifications.Clear();

            var controller = new NotificationsController();

            var notification = new Notification
            {
                UserId = "test-user",
                Message = "Test message"
            };

            // ACT
            controller.Send(notification);

            // ASSERT: проверяем, что в хранилище появилась запись
            Assert.Single(NotificationsStore.Notifications);
            Assert.Equal("test-user", NotificationsStore.Notifications[0].UserId);
            Assert.Equal("Test message", NotificationsStore.Notifications[0].Message);
        }
    }
}
