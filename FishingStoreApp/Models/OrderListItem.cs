namespace FishingStoreApp.Models
{
    public class OrderListItem
    {
        public int Id { get; set; }
        public string Date { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public int ItemsCount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
