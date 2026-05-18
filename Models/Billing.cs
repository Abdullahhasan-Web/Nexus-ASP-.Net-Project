using System;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class Billing
    {
        public int BillingId { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public int PlanId { get; set; }
        public Plan Plan { get; set; }

        public DateTime BillDate { get; set; }

        public decimal Amount { get; set; }

        public decimal ServiceTaxPercent { get; set; } = 12.24m;

        public decimal TotalAmount { get; set; }

        public bool IsPaid { get; set; }

        public DateTime? PaidOn { get; set; }
    }
}