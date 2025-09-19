using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace CPP.Frontend.Services.Cache {
    public interface ICacheService {
        IReadOnlyDictionary<string, object> CachedData { get; }
        string APIURL { get; }
        string AppURL { get; }
    }


    public class CacheService : ICacheService {
        private readonly ReadOnlyDictionary<string, object> _cachedData;
        private readonly Dictionary<string, object> cachedData = new Dictionary<string, object>();
        //private readonly IHttpClientFactory _httpClient;

        public string APIURL { get; private set; }
        public string AppURL { get; private set; }

        public IReadOnlyDictionary<string, object> CachedData => _cachedData;

        public CacheService(IHttpClientFactory httpClient, string apiUrl, string appUrl) {
            _cachedData = new ReadOnlyDictionary<string, object>(cachedData);
            APIURL = apiUrl;
            AppURL = appUrl;
        }

    }
}
