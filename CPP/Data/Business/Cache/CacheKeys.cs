namespace CPP.Data.Business.Cache
{
    public static class CacheKeys
    {
        public static readonly string Items = GenerateCacheKey(nameof(CacheHelper.GetItems));
        public static readonly string PricingItems = GenerateCacheKey(nameof(CacheHelper.GetPricingItems));

        private static string GenerateCacheKey(string key) => $"{nameof(CacheHelper)}:{key}";
    }
}
