namespace NEXUS_SERVICE_MARKETING_SYSTEM.viewModels
{
    public class OrderItem
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int StockCount { get; set; }
        public decimal Price { get; set; }
        public string? img { get; set; }
        public string? desc { get; set; }
        public DateTime date { get; set; }
    }
}
