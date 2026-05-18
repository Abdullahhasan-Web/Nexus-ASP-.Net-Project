//using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.EntityFrameworkCore;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class orderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int StockCount { get; set; }
        [Precision(18, 2)]
        public decimal Price { get; set; }
        public Product Product { get; set; }
        public Order Order { get; set; }

    }
}
