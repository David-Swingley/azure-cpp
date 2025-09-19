using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;

using CPP.Data.Business.App;
using CPP.Data.Business.Sessions;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;

namespace CPP.API.Filters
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
        private const string AuthHeaderName = "Authorization";
        private const string AuthMethodName = "Bearer ";
        private const string AppHeaderName = "CPP-App";

        private readonly Data.IDataService _db;
        private readonly ushort[] _loginTypes;

        public AuthorizeActionFilter(Data.IDataService db, ushort[] loginTypes)
        {
            _db = db;
            _loginTypes = loginTypes;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            HttpRequest request = context.HttpContext.Request;

            ValidateSecureChannel(request);

            string authHeader = GetRequestHeaderValue(request, AuthHeaderName);
            string key = string.Empty;
            if (!string.IsNullOrWhiteSpace(authHeader) && authHeader.StartsWith(AuthMethodName))
            {
                key = authHeader.Substring(AuthMethodName.Length);
            }

            if (string.IsNullOrWhiteSpace(key))
            {
                throw new AuthenticationException("You must send your credentials using the Authorization header");
            }
            if (!Enum.TryParse(GetRequestHeaderValue(request, AppHeaderName), true, out AppType app))
            {
                throw new AuthenticationException("You must send the application type using the CPP-App header");
            }

            SessionUser sessionUser = await _db.Session.Validate(key, app);

            if (sessionUser != null &&
                (_loginTypes.Length == 0 || _loginTypes.Contains(sessionUser.LoginType)))
            {
                SetUser(context, sessionUser);

                await next();
            }
            else
            {
                context.Result = new UnauthorizedResult();
            }
        }

        private static void ValidateSecureChannel(HttpRequest request)
        {
            if (!request.IsHttps)
            {
                throw new AuthenticationException("This service must be called using HTTPS");
            }
        }

        private static string GetRequestHeaderValue(HttpRequest request, string headerName)
        {
            return request.Headers.TryGetValue(headerName, out StringValues headerValues) ? headerValues.First() : null;
        }

        private void SetUser(ActionExecutingContext context, SessionUser user)
        {
            if (context.HttpContext.User.Identity?.IsAuthenticated == true)
            {
                return;
            }

            List<Claim> claims = new()
            {
                new Claim(ClaimTypes.Name, user.Name ?? string.Empty),
                new Claim(ClaimTypes.Role, user.LoginType.ToString()),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.UserData, user.DataJson)
            };
            ClaimsIdentity identity = new(claims, nameof(CPP));

            context.HttpContext.User = new ClaimsPrincipal(identity);
        }
    }
}
