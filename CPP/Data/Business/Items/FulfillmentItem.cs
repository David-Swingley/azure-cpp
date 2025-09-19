namespace CPP.Data.Business.Items
{
    public class FulfillmentItem
    {
        public long? LocationItemId { get; set; }

        public long? ReplacementOrderItemId { get; set; }

        public long? FulfillmentOrderItemId { get; set; }

        public long? UpdateOrderItemId { get; set; }

        public long LocationId { get; set; }

        public int? ItemId { get; set; }

        public string Item { get; set; }

        public int Quantity { get; set; }

        public string Description { get; set; }

        public string CustomCode { get; set; }

        public decimal? Price { get; set; }
    }
}
