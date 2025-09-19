using System;

namespace CPP.Data.Business.ShippedOrders
{
    public class BulkShippedOrderEditRequest
    {
        public long[] ShippedOrderIds { get; set; } = Array.Empty<long>();

        public string SpecialInstructions { get; set; }
    }
}
