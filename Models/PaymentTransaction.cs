namespace PaymentMethod.Models
{
    public class PaymentTransaction
    {
        public int Id { get; set; }
        public string AccountId { get; set; } // Customer account
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public long Amount { get; set; } // In cents (e.g. 10000 = $100)
        public string Description { get; set; }
        public string StripeSessionId { get; set; }
        public string Status { get; set; } // Success / Cancelled
        public DateTime PaymentDate { get; set; }
    }
}
