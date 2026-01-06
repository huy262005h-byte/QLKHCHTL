using DAL;
using DAL.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace BLL.Services
{
    public class CustomerService
    {
        private readonly QLKHDbContext _context;

        public CustomerService()
        {
            _context = new QLKHDbContext();
        }

        public List<Customer> GetAllCustomers()
        {
            return _context.Customers.ToList();
        }

        public Customer GetCustomerByIdentity(string identity)
        {
            if (string.IsNullOrEmpty(identity)) return null;
            string cleanId = identity.Trim().ToLower();
            return _context.Customers.FirstOrDefault(c => 
                (c.Username != null && c.Username.ToLower() == cleanId) || 
                (c.PhoneNumber != null && c.PhoneNumber.Replace(" ", "") == identity.Replace(" ", "")) || 
                c.PhoneNumber == identity || 
                (c.Email != null && c.Email.ToLower() == cleanId));
        }

        public Customer GetCustomerByPhone(string phone)
        {
            return GetCustomerByIdentity(phone);
        }

        public void AddOrUpdateCustomer(Customer customer)
        {
            var existing = _context.Customers.Find(customer.Id);
            if (existing == null)
            {
                _context.Customers.Add(customer);
            }
            else
            {
                _context.Entry(existing).CurrentValues.SetValues(customer);
            }
            _context.SaveChanges();
        }

        public void UpdatePoints(int customerId, int addedPoints)
        {
            var customer = _context.Customers.Find(customerId);
            if (customer != null)
            {
                customer.Points += addedPoints;
                UpdateMembershipLevel(customer);
                _context.SaveChanges();
            }
        }

        private void UpdateMembershipLevel(Customer customer)
        {
            if (customer.Points >= 1000) customer.MembershipLevel = "VIP";
            else if (customer.Points >= 500) customer.MembershipLevel = "Thân thiết";
            else customer.MembershipLevel = "Mới";
        }

        public void DeleteCustomer(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                _context.SaveChanges();
            }
        }
    }
}
