using System.Collections.Generic;

namespace CPP.Data.Business.Reshipments
{
    public class ReshipmentRequest
    {
        public long ShippedOrderId { get; set; }

        public long MultiOrderLocationId { get; set; }

        public string Name { get; set; }

        public string Attention { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public List<ReshipmentRequestItem> Items { get; set; } = new();

        public bool UpdateLocationAddress { get; set; } = false;

        public string ShippingCarrier { get; set; }

        public decimal ShippingCharge { get; set; }

        public string SpecialInstructions { get; set; }
    }

    public class ReshipmentRequestItem
    {
        public int ItemId { get; set; }

        public short Quantity { get; set; }
    }
}
