using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class Checkout
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }
        public Order Order { get; set; }

        [Required]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        [Required]
        public DateTime ConfirmationDate { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentStatus { get; set; }

        public string? Notes { get; set; }
    }

}
