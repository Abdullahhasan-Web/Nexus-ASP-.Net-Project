using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }
        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [Required, MaxLength(50)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [EmailAddress, MaxLength(150)]
        public string? Email { get; set; }

        [Phone, MaxLength(20)]
        public string? ContactNumber { get; set; }

        [MaxLength(100)]
        public string? Role { get; set; } // Admin, Accounts, Retail, Technical

        public bool IsActive { get; set; } = true ;

        // Optional: link employee to a retail shop (only for retail staff)
        public int? RetailShopId { get; set; }

        [ForeignKey("RetailShopId")]
        public RetailShop? RetailShop { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.Now;

        public DateTime? LastLogin { get; set; }

        // Optional Navigation
        public ICollection<Order>? AssignedOrders { get; set; }
    }
}
