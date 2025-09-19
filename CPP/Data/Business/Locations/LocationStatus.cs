namespace CPP.Data.Business.Locations
{
    public enum LocationStatus
    {
        Inactive,
        New,
        Active,
        DidNotRenew
    }

    public static class LocationStatusExtensions
    {
        public static LocationStatus ToLocationStatusEnum(this byte locationStatus)
        {
            return (LocationStatus) locationStatus;
        }

        public static byte ToByte(this LocationStatus locationStatus)
        {
            return (byte) locationStatus;
        }
    }
}
