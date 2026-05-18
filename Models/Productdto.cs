using System.ComponentModel.DataAnnotations;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class Productdto
    {
        [Required, MaxLength(100)]
        public string ProductName { get; set; } = "";
        [Required]
        public string? Description { get; set; } = "";
        [Required]
        public int StockCount { get; set; }
        [Required]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Image is required.")]
        public IFormFile? ImageFile { get; set; }

        public int? VendorId { get; set; } 
        public Vendor? Vendor { get; set; } 
    }
}
