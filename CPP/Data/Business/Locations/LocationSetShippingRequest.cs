using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Locations {
    public class LocationSetShippingRequest {
        public string ShippingCarrier { get; set; }

        public List<Generic.Item> Locations { get; set; } = new List<Generic.Item>();
    }
}
