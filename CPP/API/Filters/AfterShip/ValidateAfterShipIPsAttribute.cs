using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

using CPP.Data.Integrations.AfterShip;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CPP.API.Filters.AfterShip
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    internal sealed class ValidateAfterShipIPsAttribute : ValidateRequestIPsAttribute
    {
        protected override IEnumerable<IPAddress> GetIPs(IServiceProvider provider)
        {
            var options = provider.GetRequiredService<IOptions<AfterShipOptions>>().Value;

            return options.WebhookIPs
                .Select(ip => IPAddress.TryParse(ip, out IPAddress ipParsed) ? ipParsed : null)
                .Where(ip => ip != null);
        }
    }
}
