namespace CPP.Data.Business.Customers
{
    public enum CustomerType
    {
        CPP,
        Multi,
        Outsolve,
        FWLLI,
    }

    public static class CustomerTypeExtensions
    {
        public static CustomerType ToCustomerTypeEnum(this int customerType)
        {
            return (CustomerType) customerType;
        }

        public static int ToInt(this CustomerType customerType)
        {
            return (int) customerType;
        }
    }
}