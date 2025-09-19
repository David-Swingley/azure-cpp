using System;
using System.Text;

using CPP.Data;

using Microsoft.Extensions.DependencyInjection;

using Microsoft.Extensions.Options;

namespace CPP.API.Filters.Internal
{
    internal sealed class ValidateInternalHmacAttribute : ValidateHmacAttribute
    {
        public ValidateInternalHmacAttribute()
            : base("hmac")
        {
        }

        protected override byte[] GetHmacKey(IServiceProvider provider)
        {
            var options = provider.GetRequiredService<IOptions<InternalOptions>>().Value;

            return Encoding.UTF8.GetBytes(options.HmacSecret);
        }
    }
}
