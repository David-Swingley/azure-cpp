using System;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Threading.Tasks;

using CPP.Backend.Models;
using CPP.Backend.Options;
using CPP.Data.Business.Security;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;

namespace CPP.Backend.Services.Sessions
{
    internal class SessionService : ISessionService
    {
        private const string CookieName = ".CPP.Backend";

        private readonly ApiOptions _options;
        private readonly IHttpClientFactory _httpClient;

        public SessionService(IOptions<ApiOptions> options, IHttpClientFactory httpClient)
        {
            _options = options.Value;
            _httpClient = httpClient;
        }

        public string BaseUrl { get; set; }

        public ConcurrentDictionary<string, AppData> Users { get; } = new();

        public async Task CreateAsync(HttpContext context, string key)
        {
            var client = _httpClient.CreateClient();

            var content = new StringContent("{\"nonce\":\"" + key + "\"}", System.Text.Encoding.UTF8,
                "application/json");
            var response = await client.PostAsync(_options.Url + "users/web-validate-session", content);
            var result = await response.Content.ReadAsStringAsync();
            content.Dispose();

            var user = JsonConvert.DeserializeObject<WebValidateSessionResponse>(result);

            if (user != null && user.UserId > 0)
            {
                var appData = new AppData
                {
                    User = new AppData.UserData
                    {
                        Id = user.UserId,
                        Name = user.Name,
                        Key = key,
                        Expires = DateTime.UtcNow.AddMinutes(45)
                    },
                    Config = new AppData.ConfigData
                    {
                        ApiUrl = _options.Url,
                        BaseUrl = BaseUrl
                    }
                };

                if (Users.ContainsKey(key))
                {
                    Users[key] = appData;
                }
                else
                {
                    Users.TryAdd(key, appData);
                }

                context.Response.Cookies.Append(
                    CookieName,
                    key,
                    new CookieOptions
                    {
                        Secure = false,
                        SameSite = SameSiteMode.Strict,
                        HttpOnly = true
                    }
                );
            }
        }

        public void Remove(HttpContext context)
        {
            var key = context.Request.Cookies[CookieName];

            if (!string.IsNullOrWhiteSpace(key))
            {
                if (Users.ContainsKey(key))
                {
                    Users.TryRemove(key, out _);
                }

                context.Response.Cookies.Delete(CookieName);
            }
        }

        public DateTime? Refresh(HttpContext context)
        {
            var key = context.Request.Cookies[CookieName];

            if (!string.IsNullOrWhiteSpace(key))
            {
                if (Users.ContainsKey(key))
                {
                    var appData = Users[key];

                    if (DateTime.UtcNow > appData.User.Expires)
                    {
                        //is it too late to refresh?
                        return null;
                    }
                    else
                    {
                        appData.User.Expires = DateTime.UtcNow.AddMinutes(45);
                        return appData.User.Expires;
                    }
                }
            }

            return null;
        }
    }
}
