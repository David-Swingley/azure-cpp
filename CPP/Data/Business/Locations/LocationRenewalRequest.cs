using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Locations {
    public class LocationRenewalRequest {
        public long CustomerId { get; set; }

        public string Invoice { get; set; }

        public DateTime RenewalDate { get; set; }

        public List<Generic.Item> Locations { get; set; } = new List<Generic.Item>();
    }
}
