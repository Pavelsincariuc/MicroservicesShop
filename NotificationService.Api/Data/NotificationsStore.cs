using NotificationService.Api.Models;

namespace NotificationService.Api.Data
{
    public static class NotificationsStore
    {
        public static List<Notification> Notifications = new List<Notification>();
        public static int Counter = 1;
    }
}
