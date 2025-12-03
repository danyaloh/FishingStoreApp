using System;
using System.Collections.Generic;

namespace FishingStoreApp.Models
{
    public class Order
    {
        public int Id { get; set; }


        public int ClientId { get; set; }
        public User Client { get; set; } = null!;

        public DateTime CreatedAt { get; set; }


        public string Status { get; set; } = "Новый";


        public decimal TotalAmount { get; set; }

        public List<OrderItem> Items { get; set; } = new();
    }
}
