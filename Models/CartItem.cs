using NEXUS_SERVICE_MARKETING_SYSTEM.Migrations;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int StockCount { get; set; }
        public Product Product { get; set; }
    }
}
