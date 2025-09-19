using System;
using System.Text;

using CPP.Data.Integrations.NetSuite;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CPP.API.Filters.NetSuite
{
    internal sealed class ValidateNetSuiteHmacAttribute : ValidateHmacAttribute
    {
        public ValidateNetSuiteHmacAttribute()
            : base("netsuite-hmac-sha256")
        {
        }

        protected override byte[] GetHmacKey(IServiceProvider provider)
        {
            var options = provider.GetRequiredService<IOptions<NetSuiteOptions>>().Value;

            return Encoding.UTF8.GetBytes(options.HmacSecret);
        }
    }
}

