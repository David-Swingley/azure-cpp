using System;

namespace CPP.Data.Business.ShippedOrders
{
    public class ShippedOrderRequest
    {
        public string Query { get; set; }

        public sbyte Status { get; set; }

        public string Location { get; set; }

        public long? CustomerId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool NoTrackingNumber { get; set; }
        
        public string? Address { get; set; }
    }
}
