using System;
using System.Collections.Generic;

using CPP.Frontend.Models;

using Microsoft.AspNetCore.Http;

namespace CPP.Frontend.Services.Sessions
{
    public interface ISessionService
    {
        string AppUrl { get; set; }

        Dictionary<string, AppData> Users { get; }

        void CreateAsync(HttpContext context, AppData.UserData login);

        void Remove(HttpContext context);

        DateTime? Refresh(HttpContext context);
    }
}
