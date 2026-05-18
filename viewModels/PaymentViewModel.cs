namespace NEXUS_SERVICE_MARKETING_SYSTEM.viewModels
{
    public class PaymentViewModel
    {
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public int Amount { get; set; } // in cents
        public string AccountId { get; set; }
        public string Description { get; set; }
    }

}
