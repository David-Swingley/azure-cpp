using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;

using Newtonsoft.Json;

namespace CPP.Data.Business.Cache
{
    public static class CacheHelper
    {
        private static DbContextOptions<DB.CPPContext> _options;
        private static IDistributedCache _cache;

        public static void Init(
            DbContextOptions<DB.CPPContext> options,
            IDistributedCache cache)
        {
            _options = options;
            _cache = cache;
        }

        public static List<DB.Entities.Item> GetItems(uint cacheTimeInSeconds = 60)
        {
            return GetValue(
                CacheKeys.Items,
                () =>
                {
                    using DB.CPPContext db = new(_options);

                    return db.Items.ToList();
                },
                cacheTimeInSeconds);
        }

        public static List<DB.Entities.PricingItem> GetPricingItems(uint cacheTimeInSeconds = 60)
        {
            return GetValue(
                CacheKeys.PricingItems,
                () =>
                {
                    using DB.CPPContext db = new(_options);

                    return db.PricingItems.ToList();
                },
                cacheTimeInSeconds);
        }

        public static void Reset(string cacheKey)
        {
            if (string.IsNullOrWhiteSpace(cacheKey))
            {
                return;
            }

            _cache.Remove(cacheKey);
        }

        private static T GetValue<T>(
            string cacheKey,
            Func<T> getValue,
            uint cacheTimeInSeconds)
            where T : new()
        {
            EnsureInitialized();

            T value = new();

            string jsonValue = _cache.GetString(cacheKey);

            if (!string.IsNullOrWhiteSpace(jsonValue))
            {
                try
                {
                    value = JsonConvert.DeserializeObject<T>(jsonValue);
                }
                catch
                {
                    // ignored
                }
            }

            if (value == null || value is ICollection { Count: 0 })
            {
                value = getValue();

                jsonValue = JsonConvert.SerializeObject(value);

                DistributedCacheEntryOptions cacheOptions = new();
                cacheOptions.SetAbsoluteExpiration(TimeSpan.FromSeconds(cacheTimeInSeconds));
                _cache.SetString(cacheKey, jsonValue, cacheOptions);
            }

            return value;
        }

        private static void EnsureInitialized()
        {
            if (_options == null || _cache == null)
            {
                throw new SystemException($"Call the {nameof(CacheHelper)}.{nameof(Init)} on the application startup!");
            }
        }
    }
}
