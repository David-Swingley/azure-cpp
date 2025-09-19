using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Threading.Tasks;
using CPP.Frontend.Services.Cache;
using System.Text.Json.Serialization;
using CPP.Frontend.Models;

namespace CPP.Frontend.Utilities {
    public class AuthorizeAttribute : TypeFilterAttribute {
        public AuthorizeAttribute() : base(typeof(AuthorizeActionFilter)) { }
    }

    public class AuthorizeActionFilter : IAsyncActionFilter {
        const string cookieName = ".CPP.Frontend";
        private readonly ICacheService _cache;
        private readonly IAntiforgery _antiForgery;

        public AuthorizeActionFilter(ICacheService cache, IAntiforgery antiForgery) {
            _cache = cache;
            _antiForgery = antiForgery;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next) {

            AppData app = new AppData();
            app.Config.ApiUrl = _cache.APIURL;
            app.Config.AppUrl = _cache.AppURL;
            app.Routing.Controller = context.RouteData.Values["Controller"].ToString().ToLower();
            app.Routing.Action = context.RouteData.Values["Action"].ToString().ToLower();
            app.Routing.XsrfToken = _antiForgery.GetAndStoreTokens(context.HttpContext).RequestToken;
            context.RouteData.Values.Add("data", app);

            await next();

        }
    }
}
