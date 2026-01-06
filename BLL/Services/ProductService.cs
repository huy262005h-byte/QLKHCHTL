using DAL;
using DAL.Entities;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class ProductService
    {
        private readonly QLKHDbContext _context;

        public ProductService()
        {
            _context = new QLKHDbContext();
        }

        public List<Product> GetAllProducts()
        {
            return _context.Products.Include("Category").ToList();
        }

        public List<Product> SearchProducts(string query)
        {
            return _context.Products.Include("Category")
                .Where(p => p.Name.Contains(query) || 
                           p.Barcode.Contains(query) || 
                           (p.Category != null && p.Category.Name.Contains(query)))
                .ToList();
        }

        public void AddProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void UpdateProduct(Product product)
        {
            var existing = _context.Products.Find(product.Id);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Barcode = product.Barcode;
                existing.CategoryId = product.CategoryId;
                existing.Price = product.Price;
                existing.StockQuantity = product.StockQuantity;
                existing.ImagePath = product.ImagePath;
                _context.SaveChanges();
            }
        }

        public void DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }

        public void UpdateStock(int productId, int quantityChange)
        {
            var product = _context.Products.Find(productId);
            if (product != null)
            {
                product.StockQuantity += quantityChange;
                _context.SaveChanges();
            }
        }
    }
}
