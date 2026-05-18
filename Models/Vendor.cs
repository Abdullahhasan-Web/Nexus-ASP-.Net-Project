using System;
using System.ComponentModel.DataAnnotations;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class Vendor
    {
        public int VendorId { get; set; }
        [Required, MaxLength(150)]
        public string VendorName { get; set; }

        public string? ContactPerson { get; set; }
        public string ContactNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? Website { get; set; }
        public string? VendorType { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Product>? Products { get; set; }
    }
}
