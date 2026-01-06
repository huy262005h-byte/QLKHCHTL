using DAL;
using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class PromotionService
    {
        private readonly QLKHDbContext _context;

        public PromotionService()
        {
            _context = new QLKHDbContext();
        }

        public List<Promotion> GetActivePromotions()
        {
            var now = DateTime.Now;
            return _context.Promotions
                .Where(p => p.IsActive && p.StartDate <= now && p.EndDate >= now)
                .ToList();
        }

        public Promotion ValidateCode(string code, string customerLevel)
        {
            var promotion = _context.Promotions.FirstOrDefault(p => p.Code == code && p.IsActive);
            if (promotion != null)
            {
                var now = DateTime.Now;
                if (promotion.StartDate <= now && promotion.EndDate >= now && promotion.Quantity > 0)
                {
                    if (promotion.TargetMembershipLevel == "All" || promotion.TargetMembershipLevel == customerLevel)
                    {
                        return promotion;
                    }
                }
            }
            return null;
        }

        public void UsePromotion(string code)
        {
            var promotion = _context.Promotions.FirstOrDefault(p => p.Code == code && p.IsActive);
            if (promotion != null && promotion.Quantity > 0)
            {
                promotion.Quantity--;
                _context.SaveChanges();
            }
        }

        public List<Promotion> GetAllPromotions()
        {
            return _context.Promotions.ToList();
        }

        public void AddPromotion(Promotion promo)
        {
            _context.Promotions.Add(promo);
            _context.SaveChanges();
        }

        public void UpdatePromotion(Promotion promo)
        {
            var existing = _context.Promotions.Find(promo.Id);
            if (existing != null)
            {
                existing.Code = promo.Code;
                existing.Description = promo.Description;
                existing.DiscountPercentage = promo.DiscountPercentage;
                existing.MaxDiscountAmount = promo.MaxDiscountAmount;
                existing.Quantity = promo.Quantity;
                existing.StartDate = promo.StartDate;
                existing.EndDate = promo.EndDate;
                existing.IsActive = promo.IsActive;
                existing.TargetMembershipLevel = promo.TargetMembershipLevel;
                _context.SaveChanges();
            }
        }

        public void DeletePromotion(int id)
        {
            var promo = _context.Promotions.Find(id);
            if (promo != null)
            {
                _context.Promotions.Remove(promo);
                _context.SaveChanges();
            }
        }
    }
}
