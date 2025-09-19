using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

using CPP.Backend.Models;

using Microsoft.AspNetCore.Http;

namespace CPP.Backend.Services.Sessions
{
    public interface ISessionService
    {
        public string BaseUrl { get; set; }

        ConcurrentDictionary<string, AppData> Users { get; }

        Task CreateAsync(HttpContext context, string key);

        void Remove(HttpContext context);

        DateTime? Refresh(HttpContext context);
    }
}
