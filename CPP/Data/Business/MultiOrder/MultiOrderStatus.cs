namespace CPP.Data.Business.MultiOrder
{
    public enum MultiOrderStatus
    {
        New = 1,
        ReadyToProcess,
        Shipped
    }

    public static class MultiOrderStatusExtensions
    {
        public static MultiOrderStatus ToMultiOrderStatusEnum(this byte multiOrderStatus)
        {
            return (MultiOrderStatus) multiOrderStatus;
        }

        public static byte ToByte(this MultiOrderStatus multiOrderStatus)
        {
            return (byte) multiOrderStatus;
        }
    }
}
