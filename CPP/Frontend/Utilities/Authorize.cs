using System;
using System.Linq;
using System.Threading.Tasks;

using CPP.Frontend.Models;
using CPP.Frontend.Services.Sessions;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CPP.Frontend.Utilities
{
    public class AuthorizeAttribute : TypeFilterAttribute
    {
        public AuthorizeAttribute(params ushort[] loginTypes)
            : base(typeof(AuthorizeActionFilter))
        {
            Arguments = new object[] { loginTypes };
        }
    }

    public class AuthorizeActionFilter : IAsyncActionFilter
    {
        private const string CookieName = ".CPP.Client";

        private readonly ISessionService _session;
        private readonly IAntiforgery _antiForgery;
        private readonly ushort[] _loginTypes;

        public AuthorizeActionFilter(ISessionService session, IAntiforgery antiForgery, ushort[] loginTypes)
        {
            _session = session;
            _antiForgery = antiForgery;
            _loginTypes = loginTypes;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            HttpRequest request = context.HttpContext.Request;
            string key = request.Cookies[CookieName];

            if (!string.IsNullOrWhiteSpace(key))
            {
                if (_session.Users.TryGetValue(key, out AppData appData) &&
                    (_loginTypes.Length == 0 || _loginTypes.Contains(appData.User.LoginType)) &&
                    DateTime.UtcNow <= appData.User.Expires)
                {
                    appData.User.Expires = DateTime.UtcNow.AddMinutes(30);
                    appData.Routing.Controller = context.RouteData.Values["Controller"]?.ToString()?.ToLower();
                    appData.Routing.Action = context.RouteData.Values["Action"]?.ToString()?.ToLower();
                    appData.Routing.XsrfToken = _antiForgery.GetAndStoreTokens(context.HttpContext).RequestToken;

                    context.RouteData.Values.Add("data", appData);

                    await next();
                }
                else
                {
                    context.Result = new LocalRedirectResult("/login?url=" + Uri.EscapeDataString(request.Path));
                }
            }
            else
            {
                context.Result = new LocalRedirectResult("/login?url=" + Uri.EscapeDataString(request.Path));
            }
        }
    }
}
