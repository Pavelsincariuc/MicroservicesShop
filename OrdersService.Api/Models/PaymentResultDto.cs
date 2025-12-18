namespace OrdersService.Api.Models
{
    public class PaymentResultDto
    {
        public bool Success { get; set; }
        public string? TransactionId { get; set; }
        public string? ErrorMessage { get; set; }
    }
}

