namespace CPP.Data.Business.ShippedOrders
{
    public enum ShippedOrderStatus
    {
        ReadyToShip = 1,
        Shipped
    }

    public static class ShippedOrderStatusExtensions
    {
        public static ShippedOrderStatus ToMultiOrderStatusEnum(this byte shippedOrderStatus)
        {
            return (ShippedOrderStatus) shippedOrderStatus;
        }

        public static byte ToByte(this ShippedOrderStatus shippedOrderStatus)
        {
            return (byte) shippedOrderStatus;
        }
    }
}
