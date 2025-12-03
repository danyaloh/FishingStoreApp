using System;
using System.Collections.Generic;
using FishingStoreApp.Models;
using Microsoft.Data.Sqlite;

namespace FishingStoreApp.Data
{
    public class ProductRepository
    {
        private readonly DataContext _context = new();


        public List<Product> GetAllProducts()
        {
            var result = new List<Product>();

            using var conn = _context.OpenConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
SELECT
    p.Id,
    p.Article,
    p.Name,
    p.Description,
    p.Price,
    p.Unit,
    p.QuantityInStock,
    p.DiscountPercent,
    p.ImagePath,

    c.Id,
    c.Name,

    m.Id,
    m.Name,

    s.Id,
    s.Name,
    s.Address,
    s.Phone
FROM Products p
LEFT JOIN Categories    c ON p.CategoryId     = c.Id
LEFT JOIN Manufacturers m ON p.ManufacturerId = m.Id
LEFT JOIN Suppliers     s ON p.SupplierId     = s.Id
ORDER BY p.Id;
";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var product = new Product
                {
                    Id = reader.GetInt32(0),
                    Article = reader.GetString(1),
                    Name = reader.GetString(2),
                    Description = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                    Price = Convert.ToDecimal(reader.GetDouble(4)),
                    Unit = reader.GetString(5),
                    QuantityInStock = reader.GetInt32(6),
                    DiscountPercent = reader.IsDBNull(7) ? 0 : Convert.ToDecimal(reader.GetDouble(7)),
                    ImagePath = reader.IsDBNull(8) ? null : reader.GetString(8)
                };

      
                if (!reader.IsDBNull(9))
                {
                    product.Category = new Category
                    {
                        Id = reader.GetInt32(9),
                        Name = reader.GetString(10)
                    };
                }

      
                if (!reader.IsDBNull(11))
                {
                    product.Manufacturer = new Manufacturer
                    {
                        Id = reader.GetInt32(11),
                        Name = reader.GetString(12)
                    };
                }

  
                if (!reader.IsDBNull(13))
                {
                    product.Supplier = new Supplier
                    {
                        Id = reader.GetInt32(13),
                        Name = reader.GetString(14),
                        Address = reader.IsDBNull(15) ? string.Empty : reader.GetString(15),
                        Phone = reader.IsDBNull(16) ? string.Empty : reader.GetString(16)
                    };
                }

                result.Add(product);
            }

            return result;
        }


        public List<Category> GetCategories()
        {
            var result = new List<Category>();

            using var conn = _context.OpenConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"SELECT Id, Name FROM Categories ORDER BY Name;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new Category
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1)
                });
            }

            return result;
        }


        public List<Manufacturer> GetManufacturers()
        {
            var result = new List<Manufacturer>();

            using var conn = _context.OpenConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"SELECT Id, Name FROM Manufacturers ORDER BY Name;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new Manufacturer
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1)
                });
            }

            return result;
        }

        public List<Supplier> GetSuppliers()
        {
            var result = new List<Supplier>();

            using var conn = _context.OpenConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"SELECT Id, Name, Address, Phone FROM Suppliers ORDER BY Name;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new Supplier
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Address = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    Phone = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
                });
            }

            return result;
        }

        public int InsertProduct(Product product)
        {
            using var conn = _context.OpenConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
INSERT INTO Products
(Article, Name, CategoryId, Description, ManufacturerId, SupplierId,
 Price, Unit, QuantityInStock, DiscountPercent, ImagePath)
VALUES
($article, $name, $categoryId, $description, $manufacturerId, $supplierId,
 $price, $unit, $quantity, $discount, $imagePath);
";

            cmd.Parameters.AddWithValue("$article", product.Article);
            cmd.Parameters.AddWithValue("$name", product.Name);
            cmd.Parameters.AddWithValue("$categoryId", product.Category != null ? product.Category.Id : 0);
            cmd.Parameters.AddWithValue("$description", (object?)product.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$manufacturerId", product.Manufacturer != null ? product.Manufacturer.Id : 0);
            cmd.Parameters.AddWithValue("$supplierId", product.Supplier != null ? product.Supplier.Id : 0);
            cmd.Parameters.AddWithValue("$price", (double)product.Price);
            cmd.Parameters.AddWithValue("$unit", product.Unit);
            cmd.Parameters.AddWithValue("$quantity", product.QuantityInStock);
            cmd.Parameters.AddWithValue("$discount", (double)product.DiscountPercent);
            cmd.Parameters.AddWithValue("$imagePath", (object?)product.ImagePath ?? DBNull.Value);

            cmd.ExecuteNonQuery();


            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT last_insert_rowid();";
            var id = (long)cmd.ExecuteScalar();

            return (int)id;
        }


        public void UpdateProduct(Product product)
        {
            using var conn = _context.OpenConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
UPDATE Products
SET Article         = $article,
    Name            = $name,
    CategoryId      = $categoryId,
    Description     = $description,
    ManufacturerId  = $manufacturerId,
    SupplierId      = $supplierId,
    Price           = $price,
    Unit            = $unit,
    QuantityInStock = $quantity,
    DiscountPercent = $discount,
    ImagePath       = $imagePath
WHERE Id = $id;
";

            cmd.Parameters.AddWithValue("$id", product.Id);
            cmd.Parameters.AddWithValue("$article", product.Article);
            cmd.Parameters.AddWithValue("$name", product.Name);
            cmd.Parameters.AddWithValue("$categoryId", product.Category != null ? product.Category.Id : 0);
            cmd.Parameters.AddWithValue("$description", (object?)product.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$manufacturerId", product.Manufacturer != null ? product.Manufacturer.Id : 0);
            cmd.Parameters.AddWithValue("$supplierId", product.Supplier != null ? product.Supplier.Id : 0);
            cmd.Parameters.AddWithValue("$price", (double)product.Price);
            cmd.Parameters.AddWithValue("$unit", product.Unit);
            cmd.Parameters.AddWithValue("$quantity", product.QuantityInStock);
            cmd.Parameters.AddWithValue("$discount", (double)product.DiscountPercent);
            cmd.Parameters.AddWithValue("$imagePath", (object?)product.ImagePath ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public bool TryDeleteProduct(int productId, out string errorMessage)
        {
            using var conn = _context.OpenConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
SELECT COUNT(1)
FROM OrderItems
WHERE ProductId = $id;
";
            cmd.Parameters.AddWithValue("$id", productId);

            var count = (long)cmd.ExecuteScalar();

            if (count > 0)
            {
                errorMessage = "Нельзя удалить товар, который уже присутствует в заказах.";
                return false;
            }


            cmd.Parameters.Clear();
            cmd.CommandText = "DELETE FROM Products WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", productId);
            cmd.ExecuteNonQuery();

            errorMessage = string.Empty;
            return true;
        }
    }
}
