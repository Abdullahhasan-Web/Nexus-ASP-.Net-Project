using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using System;
using System.ComponentModel.DataAnnotations;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class Customer1
    {
        [Key]
        public int Id { get; set; }
        public int CustomerId { get; set; }

        public string FullName { get; set; }

        public string ContactNumber { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public string UniqueAccountId { get; set; }

        public int CityId { get; set; }
        public City City { get; set; }

        public ICollection<Connection>? Connections { get; set; }

        public ICollection<Billing>? Billings { get; set; }
    }
}
