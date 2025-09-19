namespace CPP.Data.Business.FulfillmentOrders
{
    public enum FulfillmentOrderType
    {
        eCompliance,
        Renewal,
        BillOnly,
    }

    public static class FulfillmentOrderTypeExtensions
    {
        public static FulfillmentOrderType ToFulfillmentOrderTypeEnum(this int fulfillmentOrderType)
        {
            return (FulfillmentOrderType) fulfillmentOrderType;
        }

        public static int ToInt(this FulfillmentOrderType fulfillmentOrderType)
        {
            return (int) fulfillmentOrderType;
        }
    }
}
