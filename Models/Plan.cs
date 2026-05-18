using System;
using System.ComponentModel.DataAnnotations;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class Plan
    {
        public int PlanId { get; set; }
       [Required]
        public string PlanName { get; set; }

        public string PlanType { get; set; } // Broadband, Dial-up, Landline

        public string SpeedOrRate { get; set; }

        public decimal Price { get; set; }

        public string? Duration { get; set; }

        public decimal SecurityDeposit { get; set; }

        public ICollection<CustomerPlan>? CustomerPlans { get; set; }
    }
}
