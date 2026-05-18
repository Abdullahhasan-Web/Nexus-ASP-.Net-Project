using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class tblCart
    {
        [Key]
        public int Id { get; set; }
        public string? ProductName { get; set; }
        public string? Description { get; set; }
        public int StockCount { get; set; }
        public string? ImagePath { get; set; }
        //[Precision(18, 2)]
        public decimal Price { get; set; }
        public int ProductId { get; set; }
        public int? CustomerId { get; set; }

    }
}
