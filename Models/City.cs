using System.ComponentModel.DataAnnotations;
using System;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class City
    {
        public int CityId { get; set; }
        [Required, MaxLength(100)]
        public string CityName { get; set; }

        [Required, StringLength(3)]
        public string CityCode { get; set; } // Unique

        public ICollection<Customer>? Customers { get; set; }
        public ICollection<RetailShop>? RetailShops { get; set; }
    }
}
