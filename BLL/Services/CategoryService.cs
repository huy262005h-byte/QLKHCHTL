using DAL;
using DAL.Entities;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class CategoryService
    {
        private readonly QLKHDbContext _context;

        public CategoryService()
        {
            _context = new QLKHDbContext();
        }

        public List<Category> GetAllCategories()
        {
            return _context.Categories.ToList();
        }

        public Category GetCategoryById(int id)
        {
            return _context.Categories.Find(id);
        }

        public void AddCategory(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
        }

        public void UpdateCategory(Category category)
        {
            var existing = _context.Categories.Find(category.Id);
            if (existing != null)
            {
                existing.Name = category.Name;
                _context.SaveChanges();
            }
        }

        public void DeleteCategory(int id)
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
        }

        public int GetProductCountByCategory(int categoryId)
        {
            return _context.Products.Count(p => p.CategoryId == categoryId);
        }
    }
}
