using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        [Required]
        public string ProductName { get; set; }

        public string? Description { get; set; }

        public int StockCount { get; set; }
        [Precision(16, 2)]
        public decimal Price { get; set; }

        public string? ImagePath { get; set; }

        public int? VendorId { get; set; }
        public Vendor? Vendor { get; set; }
    }
}