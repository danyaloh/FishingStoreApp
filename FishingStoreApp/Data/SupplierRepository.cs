using System.Collections.Generic;
using FishingStoreApp.Models;
using Microsoft.Data.Sqlite;

namespace FishingStoreApp.Data
{
    public class SupplierRepository
    {
        private readonly DataContext _context = new();

        public List<Supplier> GetAllSuppliers()
        {
            var result = new List<Supplier>();

            using var conn = _context.OpenConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
SELECT Id, Name, Address, Phone
FROM Suppliers
ORDER BY Name;
";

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
    }
}
