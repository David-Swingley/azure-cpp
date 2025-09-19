using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CPP.Data
{
    public partial class DataInit
    {
        public static IServiceCollection AddInternal(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<InternalOptions>(
                configuration.GetSection(InternalOptions.SectionKey));

            return services;
        }
    }
}
