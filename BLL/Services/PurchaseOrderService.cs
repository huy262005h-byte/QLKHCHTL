using DAL;
using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace BLL.Services
{
    public class PurchaseOrderService
    {
        private readonly QLKHDbContext _context;

        public PurchaseOrderService()
        {
            _context = new QLKHDbContext();
        }

        public List<PurchaseOrder> GetAllOrders()
        {
            // Include Creator and Details
            return _context.PurchaseOrders
                           .Include(p => p.Creator)
                           .Include(p => p.PurchaseOrderDetails)
                           .OrderByDescending(p => p.OrderDate)
                           .ToList();
        }

        public int GetTotalOrdersCount()
        {
            return _context.PurchaseOrders.Count();
        }

        public decimal GetTotalImportValue()
        {
            return _context.PurchaseOrders.Any() ? _context.PurchaseOrders.Sum(p => p.TotalAmount) : 0;
        }

        // Add Create method later if needed
    }
}
