using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Options;
using CPP.Data.Business.Generic;

using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Services.Cache
{
    internal class CacheService : ICacheService
    {
        private static readonly Dictionary<string, string> Paths = new()
        {
            { CacheKeys.BillingTerms, "lookups/billingTerms" },
            { CacheKeys.Customers, "lookups/customers" },
            { CacheKeys.CustomersCpp, "lookups/customers/cpp" },
            { CacheKeys.CustomersMulti, "lookups/customers/multi" },
            { CacheKeys.Dashboards, "lookups/dashboards" },
            { CacheKeys.FrenchProvinces, "lookups/frenchProvinces" },
            { CacheKeys.InstallmentFrequencies, "lookups/installmentFrequency" },
            { CacheKeys.InvoiceFrequency, "lookups/invoiceFrequency" },
            { CacheKeys.Items, "lookups/items" },
            { CacheKeys.ItemPrices, "lookups/item/prices" },
            { CacheKeys.ItemGroups, "lookups/itemGroups" },
            { CacheKeys.Menus, "lookups/menus" },
            { CacheKeys.MultiOrderItemPrices, "lookups/multi-order/item/prices" },
            { CacheKeys.MultiOrderItems, "lookups/multi-order/items" },
            { CacheKeys.PlanYears, "lookups/planYears" },
            { CacheKeys.Provinces, "lookups/provinces" },
            { CacheKeys.Roles, "lookups/roles" },
            { CacheKeys.SalesReps, "lookups/sales-reps" },
            { CacheKeys.Shipments, "lookups/shipments" },
            { CacheKeys.ShippingMethods, "lookups/shippingMethods" },
            { CacheKeys.ShippingProviders, "lookups/shippingProviders" },
            { CacheKeys.SiteStatuses, "lookups/siteStatuses" },
            { CacheKeys.States, "lookups/states" },
            { CacheKeys.StatesAndProvinces, "lookups/statesAndProvinces" },
            { CacheKeys.TelecommuteRenewalYears, "lookups/telecommuteRenewalYears" },
        };

        private readonly ILogger<CacheService> _logger;
        private readonly IDistributedCache _cache;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiOptions _options;

        public CacheService(
            ILogger<CacheService> logger,
            IDistributedCache cache,
            IHttpClientFactory httpClientFactory,
            IOptions<ApiOptions> options)
        {
            _logger = logger;
            _cache = cache;
            _httpClientFactory = httpClientFactory;
            _options = options.Value;
        }

        public async Task<T> LoadAsync<T>(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return default;
            }

            return await GetCacheValueFromApiAsync<T>(key);
        }

        public async Task<IReadOnlyList<LookupItem>> LoadAsync(string key) =>
            await LoadAsync<IReadOnlyList<LookupItem>>(key);

        public async Task RefreshAsync(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return;
            }

            string cacheKey = GetCacheKey(key);
            await _cache.RemoveAsync(cacheKey);
        }

        private static string GetCacheKey(string key) =>
            $"{nameof(CacheService)}:{key}".ToLowerInvariant();

        private HttpClient GetHttpClient() =>
            _httpClientFactory.CreateClient(nameof(CacheService));

        private async Task<T> GetCacheValueFromApiAsync<T>(string key)
        {
            string cacheKey = GetCacheKey(key);
            string jsonValue = await _cache.GetStringAsync(cacheKey);

            if (string.IsNullOrWhiteSpace(jsonValue))
            {
                HttpClient client = GetHttpClient();
                try
                {
                    jsonValue = await client.GetStringAsync($"{_options.Url}{Paths[key]}");
                }
                catch (Exception e)
                {
                    _logger.LogError(e, $"Can't load the value from the API - {e.Message}");
                }

                if (string.IsNullOrWhiteSpace(jsonValue))
                {
                    return default;
                }

                DistributedCacheEntryOptions cacheOptions = new();
                cacheOptions.SetAbsoluteExpiration(TimeSpan.FromHours(1));
                await _cache.SetStringAsync(cacheKey, jsonValue, cacheOptions);
            }

            try
            {
                return JsonConvert.DeserializeObject<T>(jsonValue);
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"Can't deserialize the value - {e.Message}");

                return default;
            }
        }
    }
}
