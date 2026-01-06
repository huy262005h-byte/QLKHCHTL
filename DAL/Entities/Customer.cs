using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    [Table("Customers")]
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [StringLength(15)]
        public string PhoneNumber { get; set; }

        [StringLength(50)]
        public string Username { get; set; }

        public string PasswordHash { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        public string Address { get; set; }

        public int Points { get; set; }

        public string MembershipLevel { get; set; } // "Thân thiết", "VIP", "Diamond"

        public string AvatarPath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
