using System;

namespace CPP.Data.Business.MultiOrder
{
    public class ShippedOrder
    {
        public long LocationId { get; set; }

        public long OrderId { get; set; }

        public string InvoiceNumber { get; set; }

        public string InvoiceNumberWithSub { get; set; }

        public string Name { get; set; }

        public string Attention { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public DateTime? DateShipped { get; set; }

        public string TrackingNumber { get; set; }

        public bool EmailSent { get; set; }

        public string ShippingCarrier { get; set; }
    }
}
