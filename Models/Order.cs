using System;
using System.ComponentModel.DataAnnotations;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public string OrderCode { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public int PlanId { get; set; }
        public Plan Plan { get; set; }

        public DateTime OrderDate { get; set; }

        public string Status { get; set; } // Pending, Feasible, Connected

        public bool IsFeasible { get; set; }

        [Required]
        public string ConnectionType { get; set; } // Newly added field
        public List<orderItem> OrderItems { get; set; }

    }

}
