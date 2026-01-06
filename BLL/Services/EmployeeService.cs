using DAL;
using DAL.Entities;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class EmployeeService
    {
        private readonly QLKHDbContext _context;
        private readonly AuthService _authService;

        public EmployeeService()
        {
            _context = new QLKHDbContext();
            _authService = new AuthService();
        }

        public List<User> GetAllEmployees()
        {
            // Assuming Role "Employee" or "Admin" are the ones to manage. 
            // Maybe Admin wants to see all users except Customers.
            return _context.Users.Where(u => u.Role != "Customer").ToList();
        }

        public void AddEmployee(User user, string password)
        {
            // Use AuthService hashing
            user.PasswordHash = _authService.HashPassword(password);
            user.CreatedAt = System.DateTime.Now;
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void UpdateEmployee(User user)
        {
            var existing = _context.Users.Find(user.Id);
            if (existing != null)
            {
                existing.FullName = user.FullName;
                existing.Username = user.Username;
                existing.Role = user.Role;
                // Note: Password update usually handled separately for security
                _context.SaveChanges();
            }
        }

        public void DeleteEmployee(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }
    }
}
