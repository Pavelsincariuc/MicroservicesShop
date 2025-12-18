namespace PaymentService.Api.Models
{
    public class PaymentRequestDto
    {
        public string UserId { get; set; } = null!;
        public decimal Amount { get; set; }

        public string PaymentMethod { get; set; } = "Card"; // для примера
    }
}

