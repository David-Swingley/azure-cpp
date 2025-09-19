using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using CPP.API.Helper;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;

namespace CPP.API.Filters
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    internal abstract class ValidateHmacAttribute : ActionFilterAttribute
    {
        private readonly string _hmacParam;
        private readonly bool _useHeader;

        protected ValidateHmacAttribute(string hmacParam, bool useHeader = true)
        {
            _hmacParam = hmacParam ?? throw new ArgumentNullException(nameof(hmacParam));
            _useHeader = useHeader;
        }

        public override async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }
            if (next == null)
            {
                throw new ArgumentNullException(nameof(next));
            }

            await OnActionExecutingAsync(context);

            if (context.Result != null)
            {
                return;
            }

            OnActionExecuted(await next());
        }

        protected abstract byte[] GetHmacKey(IServiceProvider provider);

        private async Task OnActionExecutingAsync(ActionExecutingContext context)
        {
            string hmac;
            string hmacComputed;

            if (_useHeader)
            {
                if (!context.HttpContext.Request.Headers.TryGetValue(_hmacParam, out StringValues hmacHeader))
                {
                    context.Result = new ForbidResult();

                    return;
                }

                hmac = hmacHeader.ToString();
                hmacComputed = HmacHelper.GenerateHmac(
                    await GetBodyContent(context.HttpContext.Request),
                    GetHmacKey(context.HttpContext.RequestServices));
            }
            else
            {
                if (!context.HttpContext.Request.Query.TryGetValue(_hmacParam, out StringValues hmacQuery))
                {
                    context.Result = new ForbidResult();

                    return;
                }

                hmac = hmacQuery.ToString();
                hmacComputed = HmacHelper.GenerateHmac(
                    GetPathContent(context.HttpContext.Request),
                    GetHmacKey(context.HttpContext.RequestServices));
            }

            if (!string.Equals(hmac, hmacComputed))
            {
                context.Result = new ForbidResult();
            }
        }

        private async Task<string> GetBodyContent(HttpRequest request)
        {
            request.Body.Position = 0;

            using StreamReader sr = new(request.Body);

            string bodyContent = await sr.ReadToEndAsync();

            request.Body.Position = 0;

            return bodyContent;
        }

        private string GetPathContent(HttpRequest request)
        {
            Uri uri = new(request.GetDisplayUrl());

            Dictionary<string, StringValues> queryParams = QueryHelpers.ParseQuery(uri.Query);

            string updatedQuery = QueryHelpers.AddQueryString(string.Empty, queryParams
                .Where(kvp => !string.Equals(kvp.Key, _hmacParam, StringComparison.OrdinalIgnoreCase))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value));

            return $"{uri.Scheme}://{uri.Authority}{uri.AbsolutePath}{updatedQuery}";
        }
    }
}
