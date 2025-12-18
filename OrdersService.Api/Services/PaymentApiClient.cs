using System.Net.Http.Json;
using OrdersService.Api.Models;

namespace OrdersService.Api.Services
{
    public class PaymentApiClient
    {
        private readonly HttpClient _httpClient;

        public PaymentApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> ProcessPaymentAsync(string userId, decimal amount)
        {
            var request = new PaymentRequestDto
            {
                UserId = userId,
                Amount = amount,
                PaymentMethod = "Card"
            };

            var response = await _httpClient.PostAsJsonAsync("api/payments/process", request);

            if (!response.IsSuccessStatusCode)
                return false;

            var result = await response.Content.ReadFromJsonAsync<PaymentResultDto>();
            return result?.Success == true;
        }
    }
}

