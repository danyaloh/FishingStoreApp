using System;
using System.Collections.Generic;
using FishingStoreApp.Models;
using Microsoft.Data.Sqlite;

namespace FishingStoreApp.Data
{
    public class OrderRepository
    {
        private readonly DataContext _context = new();

        public void CreateSingleProductOrder(Product product, int clientId, int quantity)
        {
            using var conn = _context.OpenConnection();
            using var tx = conn.BeginTransaction();

            try
            {
                decimal itemPrice = product.Price;
                decimal discountPercent = product.DiscountPercent;
                decimal priceWithDiscount = itemPrice * (1 - discountPercent / 100m);
                decimal total = priceWithDiscount * quantity;

                using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;

                cmd.CommandText = @"
INSERT INTO Orders (ClientId, CreatedAt, Status, TotalAmount)
VALUES ($clientId, $createdAt, $status, $totalAmount);
";
                cmd.Parameters.AddWithValue("$clientId", clientId);
                cmd.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("$status", "Новый");
                cmd.Parameters.AddWithValue("$totalAmount", (double)total);
                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();
                cmd.CommandText = "SELECT last_insert_rowid();";
                long orderIdLong = (long)cmd.ExecuteScalar();
                int orderId = (int)orderIdLong;

                cmd.Parameters.Clear();
                cmd.CommandText = @"
INSERT INTO OrderItems (OrderId, ProductId, Quantity, Price, DiscountPercent)
VALUES ($orderId, $productId, $qty, $price, $discount);
";
                cmd.Parameters.AddWithValue("$orderId", orderId);
                cmd.Parameters.AddWithValue("$productId", product.Id);
                cmd.Parameters.AddWithValue("$qty", quantity);
                cmd.Parameters.AddWithValue("$price", (double)itemPrice);
                cmd.Parameters.AddWithValue("$discount", (double)discountPercent);
                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();
                cmd.CommandText = @"
UPDATE Products
SET QuantityInStock = QuantityInStock - $qty
WHERE Id = $id;
";
                cmd.Parameters.AddWithValue("$qty", quantity);
                cmd.Parameters.AddWithValue("$id", product.Id);
                cmd.ExecuteNonQuery();

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public List<OrderListItem> GetOrders()
        {
            var result = new List<OrderListItem>();

            using var conn = _context.OpenConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
SELECT 
    o.Id,
    o.CreatedAt,
    o.Status,
    o.TotalAmount,
    u.FullName,
    COUNT(oi.Id) AS ItemsCount
FROM Orders o
JOIN Users u ON o.ClientId = u.Id
LEFT JOIN OrderItems oi ON o.Id = oi.OrderId
GROUP BY o.Id, o.CreatedAt, o.Status, o.TotalAmount, u.FullName
ORDER BY o.Id DESC;
";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var item = new OrderListItem
                {
                    Id = reader.GetInt32(0),
                    Date = reader.GetString(1),
                    Status = reader.GetString(2),
                    TotalAmount = Convert.ToDecimal(reader.GetDouble(3)),
                    ClientName = reader.GetString(4),
                    ItemsCount = reader.GetInt32(5)
                };

                result.Add(item);
            }

            return result;
        }

        public void UpdateStatus(int orderId, string status)
        {
            using var conn = _context.OpenConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
UPDATE Orders
SET Status = $status
WHERE Id = $id;
";
            cmd.Parameters.AddWithValue("$status", status);
            cmd.Parameters.AddWithValue("$id", orderId);
            cmd.ExecuteNonQuery();
        }
    }
}
