namespace PaymentMethod.Models
{
    public class PaymentViewModel
    {
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public long Amount { get; set; } // In cents
        public string AccountId { get; set; }
        public string Description { get; set; }
    }

}
