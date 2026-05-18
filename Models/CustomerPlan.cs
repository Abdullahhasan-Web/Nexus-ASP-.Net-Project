namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class CustomerPlan
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer1 Customer { get; set; }

        public int PlanId { get; set; }
        public Plan Plan { get; set; }

        public DateTime StartDate { get; set; }

        public bool IsActive { get; set; }
    }
}