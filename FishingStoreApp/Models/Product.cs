namespace FishingStoreApp.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Article { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public Category Category { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
        public Manufacturer Manufacturer { get; set; } = null!;
        public Supplier Supplier { get; set; } = null!;

        public decimal Price { get; set; }
        public string Unit { get; set; } = string.Empty;
        public int QuantityInStock { get; set; }
        public decimal DiscountPercent { get; set; }
        public string? ImagePath { get; set; }
    }
}
