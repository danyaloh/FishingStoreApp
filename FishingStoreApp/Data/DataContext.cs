using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace FishingStoreApp.Data
{

    public class DataContext : IDisposable
    {
        private readonly string _dbPath;
        private readonly string _connectionString;

        public DataContext()
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var dataDir = Path.Combine(baseDir, "Data");

            if (!Directory.Exists(dataDir))
                Directory.CreateDirectory(dataDir);

            _dbPath = Path.Combine(dataDir, "store.db");
            _connectionString = $"Data Source={_dbPath}";

            EnsureDatabase();
        }

        public SqliteConnection OpenConnection()
        {
            var conn = new SqliteConnection(_connectionString);
            conn.Open();
            return conn;
        }

        private void EnsureDatabase()
        {
            bool isNew = !File.Exists(_dbPath);

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            CreateTables(connection);

            if (isNew)
            {
                SeedInitialData(connection);
            }
        }

        private void CreateTables(SqliteConnection connection)
        {
            const string script = @"
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Login TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    FullName TEXT NOT NULL,
    Role INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS Categories (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Manufacturers (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Suppliers (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Address TEXT,
    Phone TEXT
);

CREATE TABLE IF NOT EXISTS Products (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Article TEXT NOT NULL,
    Name TEXT NOT NULL,
    CategoryId INTEGER NOT NULL,
    Description TEXT,
    ManufacturerId INTEGER NOT NULL,
    SupplierId INTEGER NOT NULL,
    Price REAL NOT NULL,
    Unit TEXT NOT NULL,
    QuantityInStock INTEGER NOT NULL,
    DiscountPercent REAL NOT NULL DEFAULT 0,
    ImagePath TEXT,
    FOREIGN KEY (CategoryId) REFERENCES Categories(Id),
    FOREIGN KEY (ManufacturerId) REFERENCES Manufacturers(Id),
    FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id)
);

-- Заказы
CREATE TABLE IF NOT EXISTS Orders (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ClientId INTEGER NOT NULL,
    CreatedAt TEXT NOT NULL,
    Status TEXT NOT NULL,
    TotalAmount REAL NOT NULL,
    FOREIGN KEY (ClientId) REFERENCES Users(Id)
);

-- Позиции заказа
CREATE TABLE IF NOT EXISTS OrderItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId INTEGER NOT NULL,
    ProductId INTEGER NOT NULL,
    Quantity INTEGER NOT NULL,
    Price REAL NOT NULL,
    DiscountPercent REAL NOT NULL,
    FOREIGN KEY (OrderId) REFERENCES Orders(Id),
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
);
";
            using var cmd = connection.CreateCommand();
            cmd.CommandText = script;
            cmd.ExecuteNonQuery();
        }

        private void SeedInitialData(SqliteConnection connection)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
INSERT INTO Users (Login, PasswordHash, FullName, Role) VALUES
('client', 'client', 'Клиент Тестовый',   1),
('manager','manager','Менеджер Тестовый', 2),
('admin',  'admin',  'Администратор',     3);

INSERT INTO Categories (Name) VALUES
('Удилища'),
('Катушки'),
('Леска'),
('Приманки');

INSERT INTO Manufacturers (Name) VALUES
('Shimano'),
('Daiwa'),
('Salmo');

INSERT INTO Suppliers (Name, Address, Phone) VALUES
('ООО ""Рыболов-Опт""', 'г. Новосибирск, ул. Рыбная, 1', '+7 (383) 000-00-01'),
('ООО ""Клёвый день""', 'г. Новосибирск, ул. Озёрная, 5', '+7 (383) 000-00-02');

-- Простейшие товары
INSERT INTO Products (Article, Name, CategoryId, Description, ManufacturerId, SupplierId, Price, Unit, QuantityInStock, DiscountPercent, ImagePath) VALUES
('ROD-001', 'Удилище Shimano Basic 2.4 м',        1, 'Лёгкое удилище для начинающих.',                                 1, 1, 4500.0, 'шт', 10, 5.0, NULL),
('ROD-002', 'Удилище Daiwa River Pro 2.7 м',      1, 'Удилище для ловли на реке, средний класс.',                       2, 1, 7900.0, 'шт', 7,  10.0, NULL),
('REEL-001','Катушка Salmo Start 2000',           2, 'Недорогая катушка для лёгкого спиннинга.',                        3, 2, 3200.0, 'шт', 15, 0.0,  NULL),
('LINE-001','Леска монофильная 0.25 мм, 100 м',   3, 'Универсальная леска для большинства условий.',                    1, 2, 350.0,  'катушка', 30, 0.0,  NULL),
('LURE-001','Блесна колеблющаяся 12 г',          4, 'Базовая колеблющаяся блесна для щуки и окуня.',                   2, 1, 260.0,  'шт', 40, 0.0,  NULL),
('LURE-002','Воблер минноу 90 мм, суспендер',    4, 'Воблер для твичинга на щуку/судака, заглубление до 2 м.',          2, 1, 890.0,  'шт', 20, 15.0, NULL);

-- Пара тестовых заказов
INSERT INTO Orders (ClientId, CreatedAt, Status, TotalAmount) VALUES
(1, '2024-01-10T12:00:00', 'Новый',    890.0),
(1, '2024-01-15T15:30:00', 'Выполнен', 4500.0);

INSERT INTO OrderItems (OrderId, ProductId, Quantity, Price, DiscountPercent) VALUES
(1, 2, 1,  890.0, 15.0),
(2, 1, 1, 4500.0,  5.0);
";
            cmd.ExecuteNonQuery();
        }

        public void Dispose() { }
        
        
    }
}
