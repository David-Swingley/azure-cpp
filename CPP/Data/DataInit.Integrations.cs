using CPP.Data.Business.NetSuite;
using CPP.Data.Business.ShippedOrders;
using CPP.Data.Business.Tracking;
using CPP.Data.Integrations.AfterShip;
using CPP.Data.Integrations.NetSuite;
using CPP.Data.Integrations.Shipments;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CPP.Data
{
    public static partial class DataInit
    {
        public static IServiceCollection AddAfterShip(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<AfterShipOptions>(
                configuration.GetSection(AfterShipOptions.SectionKey));

            services.AddSingleton<ITrackingService, AfterShipService>();

            return services;
        }

        public static IServiceCollection AddNetSuite(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<NetSuiteOptions>(
                configuration.GetSection(NetSuiteOptions.SectionKey));

            services.AddTransient<NetSuiteCsvWriter>();
            services.AddTransient<NetSuiteMapper>();

            return services;
        }

        public static IServiceCollection AddShipments(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<ShipmentConfirmationOptions>(
                configuration.GetSection(ShipmentConfirmationOptions.SectionKey));

            services.AddScoped<IShipmentConfirmationService, ShipmentConfirmationService>();

            return services;
        }
    }
}
