namespace FishingStoreApp.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountPercent { get; set; }

        public decimal TotalAmount =>
            Quantity * Price * (1 - DiscountPercent / 100m);
    }
}
