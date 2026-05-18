using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class RetailShop
    {
        public int RetailShopId { get; set; }
        [Required, MaxLength(100)]
        public string ShopName { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        [Phone, MaxLength(20)]
        public string? ContactNumber { get; set; }

        [EmailAddress, MaxLength(100)]
        public string? Email { get; set; }

        [Required]
        public int CityCode { get; set; } // 3-character city code

        [ForeignKey("CityCode")]
        public City? City { get; set; }

        public ICollection<Employee>? Employees { get; set; }
    }
}