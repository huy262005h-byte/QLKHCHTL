using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    [Table("Promotions")]
    public class Promotion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Code { get; set; }

        public string Description { get; set; }

        public decimal DiscountPercentage { get; set; }

        public decimal MaxDiscountAmount { get; set; }
        
        public int Quantity { get; set; } = 100; // Default limit

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;
        
        public string TargetMembershipLevel { get; set; } // All, Thân thiết, VIP...
    }
}
