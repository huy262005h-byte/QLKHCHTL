using DAL;
using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class CashflowService
    {
        private readonly QLKHDbContext _context;

        public CashflowService()
        {
            _context = new QLKHDbContext();
        }

        public decimal GetTodayRevenue()
        {
            var start = DateTime.Today;
            return _context.Orders
                .Where(o => o.OrderDate >= start)
                .Select(o => (decimal?)o.FinalAmount)
                .Sum() ?? 0;
        }

        public decimal GetPrevousDayRevenue()
        {
             var start = DateTime.Today.AddDays(-1);
             var end = DateTime.Today;
             return _context.Orders
                .Where(o => o.OrderDate >= start && o.OrderDate < end)
                .Select(o => (decimal?)o.FinalAmount)
                .Sum() ?? 0;
        }

        public List<decimal> GetRevenueLast7Days()
        {
            var data = new List<decimal>();
            for (int i = 6; i >= 0; i--)
            {
                var start = DateTime.Today.AddDays(-i);
                var end = start.AddDays(1);
                var total = _context.Orders
                    .Where(o => o.OrderDate >= start && o.OrderDate < end)
                    .Select(o => (decimal?)o.FinalAmount)
                    .Sum() ?? 0;
                data.Add(total);
            }
            return data;
        }

        public List<string> GetLast7DaysLabels()
        {
            var data = new List<string>();
            for (int i = 6; i >= 0; i--)
            {
                data.Add(DateTime.Today.AddDays(-i).ToString("dd/MM"));
            }
            return data;
        }
    }
}
