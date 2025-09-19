using System;
using System.Threading.Tasks;

using CPP.Backend.Services.Sessions;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CPP.Backend.Utilities
{
    public class AuthorizeAttribute : TypeFilterAttribute {
        public AuthorizeAttribute() : base(typeof(AuthorizeActionFilter)) { }
    }

    public class AuthorizeActionFilter : IAsyncActionFilter {
        const string cookieName = ".CPP.Backend";
        private readonly ISessionService _session;
        private readonly IAntiforgery _antiForgery;

        public AuthorizeActionFilter(ISessionService session, IAntiforgery antiForgery) {
            _session = session;
            _antiForgery = antiForgery;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next) {
            var httpContext = context.HttpContext;
            var key = httpContext.Request.Cookies[cookieName];

            if (!string.IsNullOrWhiteSpace(key)) {
                if (_session.Users.ContainsKey(key)) {
                    var session = _session.Users[key];

                    if (DateTime.UtcNow > session.User.Expires) {  //is cookie expired?
                        context.Result = new LocalRedirectResult("/login?url=" + Uri.EscapeDataString(httpContext.Request.Path));
                    }
                    else {
                        session.User.Expires = DateTime.UtcNow.AddMinutes(45);
                        session.Routing.Controller = context.RouteData.Values["Controller"].ToString().ToLower();
                        session.Routing.Action = context.RouteData.Values["Action"].ToString().ToLower();
                        session.Routing.XsrfToken = _antiForgery.GetAndStoreTokens(context.HttpContext).RequestToken;
                        context.RouteData.Values.Add("data", session);

                        await next();
                    }
                }
                else {
                    context.Result = new LocalRedirectResult("/login?url=" + Uri.EscapeDataString(httpContext.Request.Path));
                }
            }
            else {
                context.Result = new LocalRedirectResult("/login?url=" + Uri.EscapeDataString(httpContext.Request.Path));
            }
        }
    }
}
