using DAL;
using DAL.Entities;
using System.Linq;
using System;
using BLL.Utils;

namespace BLL.Services
{
    public class AuthService
    {
        private readonly QLKHDbContext _context;

        public AuthService()
        {
            _context = new QLKHDbContext();
            _context.Database.CreateIfNotExists();
            EnsureDatabaseCreated();
        }

        private void EnsureDatabaseCreated()
        {
            var commands = new[] {
                @"CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL,
                    PasswordHash TEXT NOT NULL,
                    FullName TEXT NOT NULL,
                    Role TEXT NOT NULL,
                    CreatedAt TEXT NOT NULL
                );",
                @"CREATE TABLE IF NOT EXISTS Customers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    PhoneNumber TEXT NOT NULL,
                    Username TEXT,
                    PasswordHash TEXT,
                    Email TEXT,
                    Address TEXT,
                    Points INTEGER NOT NULL,
                    MembershipLevel TEXT,
                    CreatedAt TEXT NOT NULL
                );",
                @"CREATE TABLE IF NOT EXISTS Products (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Barcode TEXT,
                    CategoryId INTEGER,
                    Price DECIMAL NOT NULL,
                    StockQuantity INTEGER NOT NULL,
                    ImagePath TEXT,
                    CreatedAt TEXT NOT NULL
                );",
                @"CREATE TABLE IF NOT EXISTS Categories (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL
                );",
                 @"CREATE TABLE IF NOT EXISTS Orders (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CustomerId INTEGER,
                    EmployeeId INTEGER NOT NULL,
                    OrderDate TEXT NOT NULL,
                    TotalAmount DECIMAL NOT NULL,
                    DiscountAmount DECIMAL NOT NULL,
                    FinalAmount DECIMAL NOT NULL,
                    PointsUsed INTEGER DEFAULT 0,
                    Status TEXT
                );",
                @"CREATE TABLE IF NOT EXISTS OrderDetails (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    OrderId INTEGER NOT NULL,
                    ProductId INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL,
                    UnitPrice DECIMAL NOT NULL,
                    SubTotal DECIMAL NOT NULL
                );",
                @"CREATE TABLE IF NOT EXISTS Promotions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Code TEXT NOT NULL,
                    Description TEXT,
                    DiscountPercentage DECIMAL NOT NULL,
                    MaxDiscountAmount DECIMAL NOT NULL,
                    Quantity INTEGER NOT NULL,
                    StartDate TEXT NOT NULL,
                    EndDate TEXT NOT NULL,
                    IsActive INTEGER NOT NULL,
                    TargetMembershipLevel TEXT
                );",
                @"CREATE TABLE IF NOT EXISTS PurchaseOrders (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SupplierName TEXT NOT NULL,
                    CreatorId INTEGER NOT NULL,
                    OrderDate TEXT NOT NULL,
                    TotalAmount DECIMAL NOT NULL,
                    Status TEXT
                );",
                @"CREATE TABLE IF NOT EXISTS PurchaseOrderDetails (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PurchaseOrderId INTEGER NOT NULL,
                    ProductId INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL,
                    ImportPrice DECIMAL NOT NULL
                );"
            };

            foreach (var cmd in commands)
            {
                try { _context.Database.ExecuteSqlCommand(cmd); } catch { }
            }

            // Migrations checks - Safer approach using Pragma
            AddColumnIfNotExists("Orders", "Status", "TEXT DEFAULT 'Completed'");
            AddColumnIfNotExists("Customers", "Username", "TEXT");
            AddColumnIfNotExists("Customers", "PasswordHash", "TEXT");
            AddColumnIfNotExists("Customers", "Email", "TEXT");
            AddColumnIfNotExists("Promotions", "Quantity", "INTEGER DEFAULT 100");
            AddColumnIfNotExists("Orders", "PointsUsed", "INTEGER DEFAULT 0");
            AddColumnIfNotExists("Customers", "AvatarPath", "TEXT");
        }

        public class TableInfo
        {
            public string name { get; set; }
        }

        private void AddColumnIfNotExists(string tableName, string columnName, string columnDef)
        {
            try
            {
                var columns = _context.Database.SqlQuery<TableInfo>($"PRAGMA table_info({tableName})").ToList();
                // Ensure columns were retrieved. If 0, table might not exist or verify failed.
                if (columns.Any() && !columns.Any(c => c.name.Equals(columnName, StringComparison.OrdinalIgnoreCase)))
                {
                    _context.Database.ExecuteSqlCommand($"ALTER TABLE {tableName} ADD COLUMN {columnName} {columnDef}");
                }
            }
            catch 
            {
                // Ignore errors to prevent crash
            }
        }

        public object Login(string identity, string password, string role)
        {
            if (string.IsNullOrEmpty(identity)) return null;
            string cleanIdentity = identity.Trim().ToLower();
            
            if (role == "Customer")
            {
                var customer = _context.Customers.FirstOrDefault(c => 
                    (c.Username != null && c.Username.ToLower() == cleanIdentity) || 
                    (c.PhoneNumber != null && c.PhoneNumber == identity));

                if (customer != null && VerifyPassword(password, customer.PasswordHash))
                {
                    return new User {
                        Username = customer.Username ?? customer.PhoneNumber, // Prefer Username, fallback to Phone
                        FullName = customer.FullName,
                        Role = "Customer"
                    };
                }
            }
            else
            {
                var user = _context.Users.FirstOrDefault(u => u.Username.ToLower() == cleanIdentity && u.Role == role);
                if (user != null && VerifyPassword(password, user.PasswordHash))
                {
                    return user;
                }
            }
            return null;
        }

        public bool RegisterCustomer(Customer customer, string password)
        {
            try
            {
                if (_context.Customers.Any(c => c.PhoneNumber == customer.PhoneNumber || (customer.Username != null && c.Username == customer.Username)))
                    return false;

                customer.PasswordHash = HashPassword(password);
                customer.CreatedAt = DateTime.Now;
                _context.Customers.Add(customer);
                _context.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        public User LoginWithGoogle(string email, string fullName)
        {
            if (string.IsNullOrEmpty(email)) return null;

            string cleanEmail = email.Trim().ToLower();
            var customer = _context.Customers.FirstOrDefault(c => c.Email != null && c.Email.ToLower() == cleanEmail);
            if (customer == null)
            {
                // Create new customer using Google Info
                customer = new Customer
                {
                    Email = email,
                    FullName = fullName,
                    Username = email, // Use email as username for Google login
                    PhoneNumber = "G-OAuth", // Use a generic indicator rather than random
                    Points = 0,
                    MembershipLevel = "Guest",
                    CreatedAt = DateTime.Now
                };
                _context.Customers.Add(customer);
                _context.SaveChanges();
            }

            return new User
            {
                Username = customer.Username ?? customer.Email,
                FullName = customer.FullName,
                Role = "Customer"
            };
        }

        public bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            if (user != null)
            {
                if (VerifyPassword(oldPassword, user.PasswordHash))
                {
                    user.PasswordHash = HashPassword(newPassword);
                    _context.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        private bool VerifyPassword(string password, string hash)
        {
            return BLL.Utils.BCrypt.Verify(password, hash);
        }

        public string HashPassword(string password)
        {
            return BLL.Utils.BCrypt.HashPassword(password);
        }
        public bool RescueAdminAccount()
        {
            try
            {
                var admin = _context.Users.FirstOrDefault(u => u.Username == "admin" && u.Role == "Admin");
                string hash = HashPassword("123");
                
                if (admin == null)
                {
                    admin = new User 
                    { 
                        Username = "admin", 
                        FullName = "Administrator", 
                        Role = "Admin", 
                        PasswordHash = hash, 
                        CreatedAt = DateTime.Now 
                    };
                    _context.Users.Add(admin);
                }
                else
                {
                    admin.PasswordHash = hash;
                }
                _context.SaveChanges();
                return true;
            }
            catch (Exception) { return false; }
        }
    }
}
