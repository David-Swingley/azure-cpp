namespace CPP.Data.Business.Customers
{
    public enum SystemOrigin
    {
        CPP,
        Multi,
    }

    public static class SystemOriginExtensions
    {
        public static SystemOrigin ToSystemOriginEnum(this int systemOrigin)
        {
            return (SystemOrigin) systemOrigin;
        }

        public static int ToInt(this SystemOrigin systemOrigin)
        {
            return (int) systemOrigin;
        }
    }
}
