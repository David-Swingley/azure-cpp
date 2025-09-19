using System;
using System.Threading.Tasks;

using CPP.Frontend.Options;

using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Frontend.Services.Cache
{
    public class CacheService : ICacheService
    {
        private readonly ILogger<CacheService> _logger;
        private readonly IDistributedCache _cache;

        private readonly IOptionsMonitor<CanadaTelecommutePostersOptions> _ctpOptions;
        private readonly IOptionsMonitor<CompletePostersOptions> _cpOptions;
        private readonly IOptionsMonitor<CompliancePostersOptions> _cnOptions;
        private readonly IOptionsMonitor<FederalContractorsOptions> _fcOptions;
        private readonly IOptionsMonitor<FillInPostersOptions> _fipOptions;
        private readonly IOptionsMonitor<RecommendedPostersOptions> _rpOptions;
        private readonly IOptionsMonitor<TelecommutePostersOptions> _tpOptions;

        public CacheService(
            ILogger<CacheService> logger,
            IDistributedCache cache,
            IOptionsMonitor<CanadaTelecommutePostersOptions> ctpOptions,
            IOptionsMonitor<CompletePostersOptions> cpOptions,
            IOptionsMonitor<CompliancePostersOptions> cnOptions,
            IOptionsMonitor<FederalContractorsOptions> fcOptions,
            IOptionsMonitor<FillInPostersOptions> fipOptions,
            IOptionsMonitor<RecommendedPostersOptions> rpOptions,
            IOptionsMonitor<TelecommutePostersOptions> tpOptions)
        {
            _logger = logger;
            _cache = cache;

            _ctpOptions = ctpOptions;
            _cpOptions = cpOptions;
            _cnOptions = cnOptions;
            _fcOptions = fcOptions;
            _fipOptions = fipOptions;
            _rpOptions = rpOptions;
            _tpOptions = tpOptions;

            // bug or feature in the .net platform
            // on any file change all the app settings are refreshed
            // so all the OnChange handlers are executed
            _ctpOptions.OnChange(o => _ = RefreshAsync(CacheKeys.CanadaTelecommutePosters));
            _cpOptions.OnChange(o => _ = RefreshAsync(CacheKeys.CompletePosters));
            _cnOptions.OnChange(o => _ = RefreshAsync(CacheKeys.ComplianceNotices));
            _fcOptions.OnChange(o => _ = RefreshAsync(CacheKeys.FederalContractors));
            _fipOptions.OnChange(o => _ = RefreshAsync(CacheKeys.FillInPosters));
            _rpOptions.OnChange(o => _ = RefreshAsync(CacheKeys.RecommendedPostings));
            _tpOptions.OnChange(o => _ = RefreshAsync(CacheKeys.TelecommutePosters));
        }

        public async Task<T> LoadAsync<T>(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return default;
            }

            return await GetCacheValueFromConfigurationAsync<T>(key);
        }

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

        private async Task<T> GetCacheValueFromConfigurationAsync<T>(string key)
        {
            string cacheKey = GetCacheKey(key);
            string jsonValue = await _cache.GetStringAsync(cacheKey);

            if (string.IsNullOrWhiteSpace(jsonValue))
            {
                dynamic value = GetOptionsValue(key);
                if (value == null)
                {
                    return default;
                }

                jsonValue = JsonConvert.SerializeObject(value);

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

        private dynamic GetOptionsValue(string key)
        {
            dynamic value = null;

            if (string.Equals(key, CacheKeys.CanadaTelecommutePosters))
            {
                value = _ctpOptions.CurrentValue;
            }
            else if (string.Equals(key, CacheKeys.CompletePosters))
            {
                value = _cpOptions.CurrentValue;
            }
            else if (string.Equals(key, CacheKeys.ComplianceNotices))
            {
                value = _cnOptions.CurrentValue;
            }
            else if (string.Equals(key, CacheKeys.FederalContractors))
            {
                value = _fcOptions.CurrentValue;
            }
            else if (string.Equals(key, CacheKeys.FillInPosters))
            {
                value = _fipOptions.CurrentValue;
            }
            else if (string.Equals(key, CacheKeys.RecommendedPostings))
            {
                value = _rpOptions.CurrentValue;
            }
            else if (string.Equals(key, CacheKeys.TelecommutePosters))
            {
                value = _tpOptions.CurrentValue;
            }

            return value;
        }
    }
}
