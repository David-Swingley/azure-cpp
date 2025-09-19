using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace CPP.API.Filters
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    internal abstract class ValidateRequestIPsAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var ip = context.HttpContext.Connection.RemoteIpAddress?.MapToIPv4();
            if (ip == null ||
                !GetIPs(context.HttpContext.RequestServices.GetRequiredService<IServiceProvider>()).Contains(ip))
            {
                context.Result = new ForbidResult();
            }
        }

        protected abstract IEnumerable<IPAddress> GetIPs(IServiceProvider provider);
    }
}
