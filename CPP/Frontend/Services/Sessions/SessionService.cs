using System;
using System.Collections.Generic;

using CPP.Frontend.Models;
using CPP.Frontend.Options;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace CPP.Frontend.Services.Sessions
{
    internal class SessionService : ISessionService
    {
        private const string CookieName = ".CPP.Client";

        private readonly ApiOptions _apiOptions;

        public SessionService(IOptions<ApiOptions> apiOptions, IOptions<AppOptions> appOptions)
        {
            _apiOptions = apiOptions.Value;

            AppUrl = appOptions.Value.Url;
        }

        public string AppUrl { get; set; }

        public Dictionary<string, AppData> Users { get; } = new();

        public void CreateAsync(HttpContext context, AppData.UserData login)
        {
            if (Users.ContainsKey(login.Key))
            {
                Users.Remove(login.Key);
            }

            if (login.UserId > 0)
            {
                var appData = new AppData
                {
                    User = login,
                    Config = new AppData.ConfigData
                    {
                        ApiUrl = _apiOptions.Url,
                        AppUrl = AppUrl
                    }
                };

                appData.User.Expires = DateTime.UtcNow.AddMinutes(30);

                Users.Add(appData.User.Key, appData);

                context.Response.Cookies.Append(
                    CookieName,
                    appData.User.Key,
                    new CookieOptions
                    {
                        Secure = true,
                        SameSite = SameSiteMode.Strict,
                        IsEssential = true,
                        HttpOnly = true
                    }
                );
            }

            //cleanup any old keys
            List<string> keysToClear = new List<string>();
            var time = DateTime.UtcNow;

            foreach (var user in Users)
            {
                if (user.Value == null || user.Value.User.Expires < time)
                {
                    keysToClear.Add(user.Key);
                }
            }

            foreach (var key in keysToClear)
            {
                if (Users.ContainsKey(key))
                {
                    Users.Remove(key);
                }
            }
        }

        public void Remove(HttpContext context)
        {
            var key = context.Request.Cookies[CookieName];

            if (!string.IsNullOrWhiteSpace(key))
            {
                if (Users.ContainsKey(key))
                {
                    Users.Remove(key);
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
                        appData.User.Expires = DateTime.UtcNow.AddMinutes(30);
                        return appData.User.Expires;
                    }
                }
            }

            return null;
        }
    }
}

