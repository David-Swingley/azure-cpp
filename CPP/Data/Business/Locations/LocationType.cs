namespace CPP.Data.Business.Locations
{
    public enum LocationType
    {
        Physical,
        eCompliance
    }

    public static class LocationTypeExtensions
    {
        public static LocationType ToLocationTypeEnum(this int locationType)
        {
            return (LocationType) locationType;
        }

        public static int ToInt(this LocationType locationType)
        {
            return (int) locationType;
        }
    }
}
