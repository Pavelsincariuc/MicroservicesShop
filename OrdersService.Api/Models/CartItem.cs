namespace OrdersService.Api.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;
        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;
        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }
    }
}


