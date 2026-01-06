using DAL;
using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BLL.Services
{
    public static class DataSeeder
    {
        public static void Seed()
        {
            // Trigger Table Creation via AuthService
            new AuthService();

            using (var context = new QLKHDbContext())
            {
                // Ensure DB is ready
                context.Database.CreateIfNotExists();

                // 1. Seed Categories
                if (!context.Categories.Any())
                {
                    var categories = new List<Category>
                    {
                        new Category { Name = "Đồ uống" },
                        new Category { Name = "Đồ ăn nhanh" },
                        new Category { Name = "Nhu yếu phẩm" },
                        new Category { Name = "Chăm sóc cá nhân" },
                        new Category { Name = "Sữa & Chế phẩm" },
                        new Category { Name = "Văn phòng phẩm" }
                    };
                    context.Categories.AddRange(categories);
                    context.SaveChanges();
                }

                // 2. Seed Products (Target > 30 items)
                if (context.Products.Count() < 10)
                {
                    var cats = context.Categories.ToList();
                    var drinks = cats.FirstOrDefault(c => c.Name == "Đồ uống");
                    var snacks = cats.FirstOrDefault(c => c.Name == "Đồ ăn nhanh");
                    var household = cats.FirstOrDefault(c => c.Name == "Nhu yếu phẩm");
                    var personal = cats.FirstOrDefault(c => c.Name == "Chăm sóc cá nhân");
                    var dairy = cats.FirstOrDefault(c => c.Name == "Sữa & Chế phẩm");
                    var stationeries = cats.FirstOrDefault(c => c.Name == "Văn phòng phẩm");

                    var products = new List<Product>();

                    // Drinks (10 items)
                    if (drinks != null)
                    {
                        products.Add(new Product { Name = "Coca Cola 330ml", CategoryId = drinks.Id, Price = 10000, StockQuantity = 100, Barcode = "89300001", ImagePath = "/Assets/Products/coca.png" });
                        products.Add(new Product { Name = "Pepsi 330ml", CategoryId = drinks.Id, Price = 10000, StockQuantity = 80, Barcode = "89300002" });
                        products.Add(new Product { Name = "Nước khoáng Lavie 500ml", CategoryId = drinks.Id, Price = 6000, StockQuantity = 120, Barcode = "89300003" });
                        products.Add(new Product { Name = "Trà xanh C2", CategoryId = drinks.Id, Price = 8000, StockQuantity = 50, Barcode = "89300004" });
                        products.Add(new Product { Name = "Sting Dâu 330ml", CategoryId = drinks.Id, Price = 12000, StockQuantity = 60, Barcode = "89300005" });
                        products.Add(new Product { Name = "Redbull Thái", CategoryId = drinks.Id, Price = 15000, StockQuantity = 40, Barcode = "89300006" });
                        products.Add(new Product { Name = "Bia Tiger Crystal", CategoryId = drinks.Id, Price = 18000, StockQuantity = 200, Barcode = "89300007" });
                        products.Add(new Product { Name = "Nước Cam Ép Twister", CategoryId = drinks.Id, Price = 12000, StockQuantity = 55, Barcode = "89300030" });
                        products.Add(new Product { Name = "Sữa Đậu Nành Fami", CategoryId = drinks.Id, Price = 7000, StockQuantity = 80, Barcode = "89300031" });
                        products.Add(new Product { Name = "Cà phê lon Highlands", CategoryId = drinks.Id, Price = 16000, StockQuantity = 45, Barcode = "89300032" });
                    }

                    // Snacks (8 items)
                    if (snacks != null)
                    {
                        products.Add(new Product { Name = "Snack Oishi Tôm", CategoryId = snacks.Id, Price = 6000, StockQuantity = 50, Barcode = "89300008" });
                        products.Add(new Product { Name = "Bánh ChocoPie (Hộp 6)", CategoryId = snacks.Id, Price = 35000, StockQuantity = 30, Barcode = "89300009" });
                        products.Add(new Product { Name = "Mì Hảo Hảo Tôm Chua Cay", CategoryId = snacks.Id, Price = 4500, StockQuantity = 500, Barcode = "89300010" });
                        products.Add(new Product { Name = "Xúc xích Vissan (Gói 4)", CategoryId = snacks.Id, Price = 18000, StockQuantity = 40, Barcode = "89300011" });
                        products.Add(new Product { Name = "Bánh gạo One One", CategoryId = snacks.Id, Price = 22000, StockQuantity = 20, Barcode = "89300012" });
                        products.Add(new Product { Name = "Kẹo Singum Cool Air", CategoryId = snacks.Id, Price = 12000, StockQuantity = 100, Barcode = "89300013" });
                        products.Add(new Product { Name = "Bánh Quy Cosy", CategoryId = snacks.Id, Price = 45000, StockQuantity = 25, Barcode = "89300033" });
                        products.Add(new Product { Name = "Kẹo dẻo Chupa Chups", CategoryId = snacks.Id, Price = 8000, StockQuantity = 60, Barcode = "89300034" });
                    }

                    // Dairy (7 items)
                    if (dairy != null)
                    {
                        products.Add(new Product { Name = "Sữa tươi Vinamilk 1L", CategoryId = dairy.Id, Price = 32000, StockQuantity = 20, Barcode = "89300014" });
                        products.Add(new Product { Name = "Sữa chua Vinamilk (Lốc 4)", CategoryId = dairy.Id, Price = 28000, StockQuantity = 30, Barcode = "89300015" });
                        products.Add(new Product { Name = "Sữa đặc Ông Thọ", CategoryId = dairy.Id, Price = 24000, StockQuantity = 25, Barcode = "89300016" });
                        products.Add(new Product { Name = "Phô mai Con Bò Cười", CategoryId = dairy.Id, Price = 35000, StockQuantity = 15, Barcode = "89300017" });
                        products.Add(new Product { Name = "Kem Merino Vani", CategoryId = dairy.Id, Price = 12000, StockQuantity = 40, Barcode = "89300018" });
                        products.Add(new Product { Name = "Sữa Chua Uống Yakult", CategoryId = dairy.Id, Price = 25000, StockQuantity = 35, Barcode = "89300035" });
                        products.Add(new Product { Name = "Váng Sữa Monte", CategoryId = dairy.Id, Price = 65000, StockQuantity = 10, Barcode = "89300036" });
                    }

                    // Household (7 items)
                    if (household != null)
                    {
                        products.Add(new Product { Name = "Khăn giấy ướt Baby", CategoryId = household.Id, Price = 25000, StockQuantity = 30, Barcode = "89300019" });
                        products.Add(new Product { Name = "Bột giặt Omo 400g", CategoryId = household.Id, Price = 20000, StockQuantity = 20, Barcode = "89300020" });
                        products.Add(new Product { Name = "Nước rửa chén Sunlight", CategoryId = household.Id, Price = 28000, StockQuantity = 25, Barcode = "89300021" });
                        products.Add(new Product { Name = "Pin AA Con Ó (Cặp)", CategoryId = household.Id, Price = 5000, StockQuantity = 100, Barcode = "89300022" });
                        products.Add(new Product { Name = "Bật lửa", CategoryId = household.Id, Price = 3000, StockQuantity = 150, Barcode = "89300023" });
                        products.Add(new Product { Name = "Giấy vệ sinh E'mos (Lốc 6)", CategoryId = household.Id, Price = 42000, StockQuantity = 40, Barcode = "89300037" });
                        products.Add(new Product { Name = "Nước Lau Sàn Vim", CategoryId = household.Id, Price = 32000, StockQuantity = 18, Barcode = "89300038" });
                    }

                    // Personal Care (6 items)
                    if (personal != null)
                    {
                        products.Add(new Product { Name = "Dầu gội Clear Men", CategoryId = personal.Id, Price = 65000, StockQuantity = 10, Barcode = "89300024" });
                        products.Add(new Product { Name = "Sữa rửa mặt Biore", CategoryId = personal.Id, Price = 45000, StockQuantity = 15, Barcode = "89300025" });
                        products.Add(new Product { Name = "Kem đánh răng PS", CategoryId = personal.Id, Price = 30000, StockQuantity = 30, Barcode = "89300026" });
                        products.Add(new Product { Name = "Bàn chải đánh răng", CategoryId = personal.Id, Price = 15000, StockQuantity = 40, Barcode = "89300027" });
                        products.Add(new Product { Name = "Khẩu trang y tế (Hộp)", CategoryId = personal.Id, Price = 35000, StockQuantity = 50, Barcode = "89300028" });
                        products.Add(new Product { Name = "Xà phòng Lifebuoy", CategoryId = personal.Id, Price = 18000, StockQuantity = 60, Barcode = "89300039" });
                    }
                    
                    // Stationeries (3 items)
                    if (stationeries != null)
                    {
                        products.Add(new Product { Name = "Bút Bi Thiên Long", CategoryId = stationeries.Id, Price = 5000, StockQuantity = 200, Barcode = "89300040" });
                        products.Add(new Product { Name = "Vở Học Sinh 96 Trang", CategoryId = stationeries.Id, Price = 12000, StockQuantity = 100, Barcode = "89300041" });
                        products.Add(new Product { Name = "Dao Rọc Giấy", CategoryId = stationeries.Id, Price = 15000, StockQuantity = 30, Barcode = "89300042" });
                    }

                    context.Products.AddRange(products);
                    context.SaveChanges();
                }

                // 3. Seed Users (Ensure default accounts exist)
                // Remove the count check to ensure we always verify existence of default users
                {
                    string commonHash = BLL.Utils.BCrypt.HashPassword("123");

                    var users = new List<User>
                    {
                        new User { Username = "nv_banhang1", FullName = "Trần Thị Thu", Role = "Employee", PasswordHash = commonHash, CreatedAt = DateTime.Now },
                        new User { Username = "nv_banhang2", FullName = "Lê Văn Hùng", Role = "Employee", PasswordHash = commonHash, CreatedAt = DateTime.Now },
                        new User { Username = "nv_kho", FullName = "Phạm Quốc Bảo", Role = "Employee", PasswordHash = commonHash, CreatedAt = DateTime.Now },
                        new User { Username = "quanly", FullName = "Nguyễn Hoàng Nam", Role = "Admin", PasswordHash = commonHash, CreatedAt = DateTime.Now },
                        new User { Username = "admin", FullName = "Administrator", Role = "Admin", PasswordHash = commonHash, CreatedAt = DateTime.Now }
                    };
                    
                    foreach (var u in users)
                    {
                        if (!context.Users.Any(dbU => dbU.Username == u.Username))
                        {
                            context.Users.Add(u);
                        }
                    }
                    context.SaveChanges();
                }

                // 4. Seed Customers (Target ~10 customers)
                if (context.Customers.Count() < 5)
                {
                     string commonHash = BLL.Utils.BCrypt.HashPassword("123");
                     var customers = new List<Customer>
                     {
                         // VIP
                         new Customer { FullName = "Nguyễn Văn Phú", PhoneNumber = "0909123456", Username="phuvip", PasswordHash=commonHash, Address = "Q.1, TP.HCM", Points = 5200, MembershipLevel = "VIP", CreatedAt = DateTime.Now.AddDays(-300) },
                         new Customer { FullName = "Trần Thanh Hằng", PhoneNumber = "0918765432", Username="hangtran", PasswordHash=commonHash, Address = "Q.3, TP.HCM", Points = 6100, MembershipLevel = "VIP", CreatedAt = DateTime.Now.AddDays(-250) },
                         
                         // Loyal (Thân thiết)
                         new Customer { FullName = "Lê Thị Mai", PhoneNumber = "0933112233", Username="maile", PasswordHash=commonHash, Address = "Q. Bình Thạnh, TP.HCM", Points = 2500, MembershipLevel = "Thân thiết", CreatedAt = DateTime.Now.AddDays(-150) },
                         new Customer { FullName = "Phạm Hoàng Quân", PhoneNumber = "0977889900", Username="quanpham", PasswordHash=commonHash, Address = "Q. Phú Nhuận, TP.HCM", Points = 1800, MembershipLevel = "Thân thiết", CreatedAt = DateTime.Now.AddDays(-100) },
                         new Customer { FullName = "Vũ Minh Tuấn", PhoneNumber = "0944556677", Username="tuanvu", PasswordHash=commonHash, Address = "Q. Tân Bình, TP.HCM", Points = 3200, MembershipLevel = "Thân thiết", CreatedAt = DateTime.Now.AddDays(-200) },

                         // New/Standard
                         new Customer { FullName = "Đinh Văn Ba", PhoneNumber = "0966123789", Username="bavandinh", PasswordHash=commonHash, Address = "Q.12, TP.HCM", Points = 50, MembershipLevel = "Mới", CreatedAt = DateTime.Now.AddDays(-10) },
                         new Customer { FullName = "Hoàng Thị Cúc", PhoneNumber = "0988987654", Username=null, PasswordHash=null, Address = null, Points = 0, MembershipLevel = "Mới", CreatedAt = DateTime.Now.AddDays(-5) }, // Walk-in, no account
                         new Customer { FullName = "Ngô Kiến Huy", PhoneNumber = "0902345678", Username="huyngo", PasswordHash=commonHash, Address = "Thủ Đức, TP.HCM", Points = 120, MembershipLevel = "Mới", CreatedAt = DateTime.Now.AddDays(-20) },
                         new Customer { FullName = "Bùi Anh Tuấn", PhoneNumber = "0912345999", Username="tuanbui", PasswordHash=commonHash, Address = "Q. Gò Vấp, TP.HCM", Points = 300, MembershipLevel = "Mới", CreatedAt = DateTime.Now.AddDays(-40) },
                         new Customer { FullName = "Cao Thái Sơn", PhoneNumber = "0939876543", Username="soncao", PasswordHash=commonHash, Address = "Q.7, TP.HCM", Points = 10, MembershipLevel = "Mới", CreatedAt = DateTime.Now.AddDays(-2) }
                     };

                     context.Customers.AddRange(customers);
                     context.SaveChanges();
                }

                // 5. Seed Promotions (20 items)
                if (!context.Promotions.Any())
                {
                    var promotions = new List<Promotion>
                    {
                        new Promotion { Code = "SUMMER2025", Description = "Khuyến mãi chào hè", DiscountPercentage = 10, MaxDiscountAmount = 50000, Quantity = 100, StartDate = DateTime.Now.AddDays(-10), EndDate = DateTime.Now.AddDays(20), IsActive = true, TargetMembershipLevel = "All" },
                        new Promotion { Code = "VIP50", Description = "Giảm giá cho khách VIP", DiscountPercentage = 15, MaxDiscountAmount = 100000, Quantity = 50, StartDate = DateTime.Now.AddDays(-5), EndDate = DateTime.Now.AddDays(30), IsActive = true, TargetMembershipLevel = "VIP" },
                        new Promotion { Code = "NEWMEMBER", Description = "Chào mừng thành viên mới", DiscountPercentage = 20, MaxDiscountAmount = 30000, Quantity = 200, StartDate = DateTime.Now, EndDate = DateTime.Now.AddMonths(1), IsActive = true, TargetMembershipLevel = "New" },
                        new Promotion { Code = "FLASH12", Description = "Flash Sale 12/12", DiscountPercentage = 50, MaxDiscountAmount = 200000, Quantity = 10, StartDate = DateTime.Now.AddDays(-30), EndDate = DateTime.Now.AddDays(-29), IsActive = false, TargetMembershipLevel = "All" }, // Expired
                    };

                    // Generate more to reach ~20
                    for (int i = 1; i <= 16; i++)
                    {
                        promotions.Add(new Promotion 
                        { 
                            Code = $"PROMO{i:00}", 
                            Description = $"Khuyến mãi tháng {i%12 + 1}", 
                            DiscountPercentage = 5 + (i % 5)*2, 
                            MaxDiscountAmount = 20000 + (i*1000), 
                            StartDate = DateTime.Now.AddDays(-i), 
                            EndDate = DateTime.Now.AddDays(30-i), 
                            IsActive = true,
                            TargetMembershipLevel = i % 2 == 0 ? "All" : "VIP"
                        });
                    }
                    context.Promotions.AddRange(promotions);
                    context.SaveChanges();
                }

                // 6. Seed Purchase Orders (Import History with Big Brands)
                if (!context.PurchaseOrders.Any())
                {
                    var adminUser = context.Users.FirstOrDefault(u => u.Role == "Admin");
                    var products = context.Products.ToList();
                    if (adminUser != null && products.Any())
                    {
                        var suppliers = new[] { "Vinamilk", "Coca-Cola Vietnam", "Unilever", "P&G", "Nestlé", "Acecook", "Masan Consumer", "Sapporo", "Heineken", "Thien Long Group" };
                        var orders = new List<PurchaseOrder>();
                        var random = new Random();

                        for (int i = 0; i < 15; i++)
                        {
                            var supplier = suppliers[random.Next(suppliers.Length)];
                            var order = new PurchaseOrder
                            {
                                SupplierName = supplier,
                                CreatorId = adminUser.Id,
                                OrderDate = DateTime.Now.AddDays(-random.Next(1, 120)),
                                Status = "Đã nhập kho",
                                PurchaseOrderDetails = new List<PurchaseOrderDetail>()
                            };

                            int detailCount = random.Next(2, 6);
                            decimal total = 0;
                            for (int j = 0; j < detailCount; j++)
                            {
                                var prod = products[random.Next(products.Count)];
                                int qty = random.Next(50, 200);
                                decimal importPrice = prod.Price * 0.7m; 
                                total += qty * importPrice;

                                order.PurchaseOrderDetails.Add(new PurchaseOrderDetail
                                {
                                    ProductId = prod.Id,
                                    Quantity = qty,
                                    ImportPrice = importPrice
                                });
                            }
                            order.TotalAmount = total;
                            orders.Add(order);
                        }
                        context.PurchaseOrders.AddRange(orders);
                        context.SaveChanges();
                    }
                }

                // 7. Seed Sales Orders (For Reports)
                if (!context.Orders.Any())
                {
                    var employee = context.Users.FirstOrDefault(u => u.Role == "Employee");
                    var customers = context.Customers.ToList();
                    var products = context.Products.ToList();
                    var random = new Random();
                    
                    if (employee != null && products.Any())
                    {
                        var salesOrders = new List<Order>();
                        // Create orders distributed over last 6 months
                         for (int i = 0; i < 50; i++)
                        {
                            var orderDate = DateTime.Now.AddDays(-random.Next(0, 180));
                            // Randomly assign a customer or null (guest)
                            int? customerId = null;
                            if (customers.Any() && random.Next(0, 100) > 40) // 60% chance to be a registered customer
                            {
                                customerId = customers[random.Next(customers.Count)].Id;
                            }

                            var order = new Order
                            {
                                OrderDate = orderDate,
                                EmployeeId = employee.Id,
                                CustomerId = customerId, 
                                Status = "Complete",
                                OrderDetails = new List<OrderDetail>()
                            };

                            int itemCount = random.Next(1, 5);
                            decimal total = 0;
                            for (int j = 0; j < itemCount; j++)
                            {
                                var prod = products[random.Next(products.Count)];
                                int qty = random.Next(1, 5);
                                decimal price = prod.Price;
                                total += qty * price;

                                order.OrderDetails.Add(new OrderDetail
                                {
                                    ProductId = prod.Id,
                                    Quantity = qty,
                                    UnitPrice = price,
                                    SubTotal = qty * price
                                });
                            }
                            order.FinalAmount = total;
                            salesOrders.Add(order);
                        }
                        context.Orders.AddRange(salesOrders);
                        context.SaveChanges();
                    }
                }

                // 8. Fix Potential Missing Categories
                var orphanedProducts = context.Products.Where(p => p.CategoryId == 0).ToList();
                if (orphanedProducts.Any())
                {
                    var defaultCat = context.Categories.FirstOrDefault();
                    if (defaultCat != null)
                    {
                        foreach (var p in orphanedProducts)
                        {
                            p.CategoryId = defaultCat.Id;
                        }
                        context.SaveChanges();
                    }
                }
            }
        }
    }
}
