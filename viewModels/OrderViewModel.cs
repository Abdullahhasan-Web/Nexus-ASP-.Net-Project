using NEXUS_SERVICE_MARKETING_SYSTEM.viewModels;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.viewModels
{
    public class OrderViewModel
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string ShippingAddress { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new();
    }
} 
