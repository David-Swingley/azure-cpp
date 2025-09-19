using System;
using System.Text;

using CPP.Data.Integrations.AfterShip;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CPP.API.Filters.AfterShip
{
    internal sealed class ValidateAfterShipHmacAttribute : ValidateHmacAttribute
    {
        public ValidateAfterShipHmacAttribute()
            : base("aftership-hmac-sha256")
        {
        }

        protected override byte[] GetHmacKey(IServiceProvider provider)
        {
            var options = provider.GetRequiredService<IOptions<AfterShipOptions>>().Value;

            return Encoding.UTF8.GetBytes(options.WebhookSecret);
        }
    }
}
