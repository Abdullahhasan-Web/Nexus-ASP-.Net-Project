using System;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class Connection
    {
        public int ConnectionId { get; set; }
        public string ConnectionType { get; set; } // Dial-up, Broadband, Phone

        public string ConnectionCode { get; set; } // D101000000000001

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public string Status { get; set; } // Active, TempInactive, PermInactive

        public DateTime AssignedDate { get; set; }

        public int PlanId { get; set; }
        public Plan Plan { get; set; }
    }
}
