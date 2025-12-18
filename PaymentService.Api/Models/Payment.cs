namespace PaymentService.Api.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;
        public decimal Amount { get; set; }

        public string Status { get; set; } = null!; // e.g. "Success", "Failed"
        public string? ErrorMessage { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? ExternalTransactionId { get; set; }
    }
}

