using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using CPP.Data.DB.Entities;

namespace CPP.Data.Business.ShipmentQueues {
    public class ShipmentQueueItem {
        public long ShipmentQueueId { get; set; }
        public long LocationId { get; set; }

        public DateTime? LocationEndDate { get; set; }
        public long ShipmentId { get; set; }
        public string ShipmentName { get; set; }

        public string CustomerName { get; set; }

        public string Invoice { get; set; }

        public string Name { get; set; }

        public string Attention { get; set; }

        public string Address1 { get; set; }

        public byte Status { get; set; }

        public string City { get; set; }

        public string State { get; set; }
        public string Zip { get; set; }

        public bool IsVerified { get; set; }

        public bool IsExpired { get; internal set; } = false;
        public string Item { get; set; }
        public short Quantity { get; set; }
        public string Description { get; set; }

        public bool IsOnHold { get; internal set; } = false;

        public string Email { get; set; }
        public List<string> Items { get; internal set; }

        public string ComplianceCode { get; set; }
    }
}
