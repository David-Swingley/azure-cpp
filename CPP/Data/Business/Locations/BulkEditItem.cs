using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Locations {
    public class BulkEditItem {
        public long CustomerId { get; set; }

        public string State { get; set; }

        public long ItemId { get; set; }

        public bool IsBadAddress { get; set; } = false;

        public bool IsRenewalRequested { get; set; } = false;

        public bool IsOnHold { get; set; } = false;
    }
}
