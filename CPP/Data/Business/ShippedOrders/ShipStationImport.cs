using System;

using CPP.Data.Business.Tracking;

namespace CPP.Data.Business.ShippedOrders
{
    public class ShipStationImport
    {
        public long? TrackingOrderID { get; set; } = 0;

        public string ShipReason { get; set; }

        public long CustomerID { get; set; }

        public long AddressID { get; set; }

        public string Email { get; set; }

        public string Invoice { get; set; }

        public string Company { get; set; }

        public string Contact { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Phone { get; set; }

        public short Quantity { get; set; }
        public string Item { get; set; }
        public string Description { get; set; }

        public string SpecialInstructions { get; set; }
        public string Memo { get; set; }

        public string TrackingNumber { get; set; }

        public DateTime? ShipDate { get; set; }

        public TrackingStatus? TrackingStatus { get; set; }

        public DateTime? DateDelivered { get; set; }

        public string Carrier { get; set; }
    }
}
