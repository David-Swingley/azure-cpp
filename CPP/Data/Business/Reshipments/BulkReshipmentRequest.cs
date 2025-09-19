using System;

namespace CPP.Data.Business.Reshipments
{
    public class BulkReshipmentRequest
    {
        public long[] ShippedOrderIds { get; set; } = Array.Empty<long>();

        public long[] MultiOrderLocationIds { get; set; } = Array.Empty<long>();

        public string ShippingCarrier { get; set; }

        public decimal ShippingCharge { get; set; }

        public string SpecialInstructions { get; set; }
    }
}
