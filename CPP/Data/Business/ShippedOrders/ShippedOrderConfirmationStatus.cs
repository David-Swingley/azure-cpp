namespace CPP.Data.Business.ShippedOrders
{
    public enum ShippedOrderConfirmationStatus
    {
        Pending = 0,
        Confirmed
    }

    public static class ShippedOrderConfirmationStatusExtensions
    {
        public static ShippedOrderConfirmationStatus ToShippedOrderConfirmationStatusEnum(this int shippedOrderConfirmationStatus)
        {
            return (ShippedOrderConfirmationStatus) shippedOrderConfirmationStatus;
        }

        public static int ToInt(this ShippedOrderConfirmationStatus shippedOrderConfirmationStatus)
        {
            return (int) shippedOrderConfirmationStatus;
        }
    }
}
