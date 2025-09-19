namespace CPP.Data.Business.ShippedOrders
{
    public enum ShippedOrderType
    {
        Regular = 0,
        Reship = 1,
        Revision = 2,
        Renewal = 3,
        Replacement = 4,
        QuantityUpdate = 5,
        ECompliance = 6,
        BillOnly = 7,
    }

    public static class ShippedOrderTypeExtensions
    {
        public static readonly int[] HiddenTypes =
        {
            ShippedOrderType.Renewal.ToInt(),
            ShippedOrderType.ECompliance.ToInt(),
            ShippedOrderType.BillOnly.ToInt(),
        };

        public static ShippedOrderType ToShippedOrderTypeEnum(this int shippedOrderType)
        {
            return (ShippedOrderType) shippedOrderType;
        }

        public static int ToInt(this ShippedOrderType shippedOrderType)
        {
            return (int) shippedOrderType;
        }
    }
}
