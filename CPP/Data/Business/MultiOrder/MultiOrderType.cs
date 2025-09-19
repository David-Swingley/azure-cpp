namespace CPP.Data.Business.MultiOrder
{
    public enum MultiOrderType
    {
        Regular = 0,
        Reship = 1,
    }

    public static class MultiOrderTypeExtensions
    {
        public static MultiOrderType ToMultiOrderTypeEnum(this int multiOrderType)
        {
            return (MultiOrderType) multiOrderType;
        }

        public static int ToInt(this MultiOrderType multiOrderType)
        {
            return (int) multiOrderType;
        }
    }
}
