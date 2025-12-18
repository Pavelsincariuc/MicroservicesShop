using System.Net.Http.Json;

namespace OrdersService.Api.Services
{
    public class NotificationApiClient
    {
        private readonly HttpClient _http;

        public NotificationApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task SendOrderCreatedAsync(string userId, int orderId)
        {
            var payload = new
            {
                userId = userId,
                message = $"Ваш заказ #{orderId} успешно создан"
            };

            // POST https://.../api/Notifications/send
            await _http.PostAsJsonAsync("api/Notifications/send", payload);
        }
    }
}

