using System;
using System.Text;

using CPP.API.Helper;
using CPP.Data;

using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;

using Microsoft.Extensions.Options;

namespace CPP.API.Filters.Internal
{
    internal sealed class ValidateInternalHmacQueryAttribute : ValidateHmacAttribute
    {
        private const string HmacParam = "hmac";

        public ValidateInternalHmacQueryAttribute()
            : base(HmacParam, false)
        {
        }

        protected override byte[] GetHmacKey(IServiceProvider provider)
        {
            var options = provider.GetRequiredService<IOptions<InternalOptions>>().Value;

            return Encoding.UTF8.GetBytes(options.HmacSecret);
        }

        public string AppendHmac(string url, IServiceProvider provider)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return url;
            }

            return QueryHelpers.AddQueryString(
                url,
                HmacParam,
                HmacHelper.GenerateHmac(url, GetHmacKey(provider)));
        }
    }
}
