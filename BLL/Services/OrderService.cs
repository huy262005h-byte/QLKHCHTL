using DAL;
using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class OrderService
    {
        private readonly QLKHDbContext _context;

        public OrderService()
        {
            _context = new QLKHDbContext();
        }

        public void CreateOrder(Order order, int pointsUsed = 0)
        {
            var configService = new ConfigService();
            var config = configService.GetConfig();
            
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    _context.Orders.Add(order);
                    _context.SaveChanges();

                    if (order.CustomerId.HasValue)
                    {
                        order.PointsUsed = pointsUsed;
                        // 1. Earn points (Dynamic Config)
                        int unit = config.PointsPerUnitCurrency > 0 ? config.PointsPerUnitCurrency : 10000;
                        int pointsEarned = (int)(order.FinalAmount / unit);
                        
                        // 2. Deduct used points
                        int netPoints = pointsEarned - pointsUsed;
                        
                        // Update Customer
                        var customer = _context.Customers.Find(order.CustomerId.Value);
                        if (customer != null)
                        {
                            customer.Points += netPoints;
                            if (customer.Points < 0) customer.Points = 0; // Safety

                            // Membership logic (Dynamic Config)
                            // Sort levels descending by MinPoints to find the highest matching level
                            var matchedLevel = config.Levels
                                .OrderByDescending(l => l.MinPoints)
                                .FirstOrDefault(l => customer.Points >= l.MinPoints);
                                
                            customer.MembershipLevel = matchedLevel?.Name ?? "Mới";
                        }
                    }

                    foreach (var detail in order.OrderDetails)
                    {
                        var product = _context.Products.Find(detail.ProductId);
                        if (product != null)
                        {
                            product.StockQuantity -= detail.Quantity;
                        }
                    }

                    _context.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public List<Order> GetAllOrders()
        {
            return _context.Orders.ToList();
        }

        public List<Order> GetRecentOrders(int count)
        {
            return _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(count)
                .ToList();
        }

        public List<Order> GetOrdersByCustomerId(int customerId)
        {
            return _context.Orders
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
        }
        public void UpdateOrderStatus(int orderId, string newStatus, int? employeeId = null)
        {
            var order = _context.Orders.Find(orderId);
            if (order != null)
            {
                order.Status = newStatus;
                if (employeeId.HasValue) order.EmployeeId = employeeId.Value;
                _context.SaveChanges();
            }
        }

        public void CancelOrder(int orderId)
        {
            var order = _context.Orders.Find(orderId);
            if (order != null && order.Status != "Cancelled")
            {
                order.Status = "Cancelled";
                
                // Return stock
                foreach (var detail in order.OrderDetails)
                {
                    var product = _context.Products.Find(detail.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity += detail.Quantity;
                    }
                }
                
                _context.SaveChanges();
            }
        }

        public void Refresh()
        {
            // Utility to refresh context if needed, though using same context for update avoids this.
            // But if external updates happen, we might need to reload. 
            // For now, simple EF 6 local cache might be an issue if we don't reload.
            // Actually, best to just reload entities from DB.
            // A simple way is to dispose current context and create new one, but _context is readonly.
            // We can rely on 'GetAllOrders' returning tracked entities.
            // If we update via this service, they are updated.
        }
    }
}
