using FishingStoreApp.Data;
using FishingStoreApp.Models;
using Microsoft.Data.Sqlite;

namespace FishingStoreApp.Services
{
    public class AuthService
    {
        public User? Login(string login, string password)
        {
            using var ctx = new DataContext();
            using var conn = ctx.OpenConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
SELECT Id, Login, PasswordHash, FullName, Role
FROM Users
WHERE Login = $login AND PasswordHash = $password
";
            cmd.Parameters.AddWithValue("$login", login);
            cmd.Parameters.AddWithValue("$password", password);

            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return new User
            {
                Id = reader.GetInt32(0),
                Login = reader.GetString(1),
                PasswordHash = reader.GetString(2),
                FullName = reader.GetString(3),
                Role = (Role)reader.GetInt32(4)
            };
        }
    }
}
