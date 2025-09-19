using CPP.Data.Business.AddressGroups;
using CPP.Data.Business.Billing;
using CPP.Data.Business.BillingTerms;
using CPP.Data.Business.CustomerEmployeePDFs;
using CPP.Data.Business.CustomerLogins;
using CPP.Data.Business.Customers;
using CPP.Data.Business.Items;
using CPP.Data.Business.Locations;
using CPP.Data.Business.Logs;
using CPP.Data.Business.Lookups;
using CPP.Data.Business.MultiOrder;
using CPP.Data.Business.NetSuite;
using CPP.Data.Business.PDFShipments;
using CPP.Data.Business.Pricing;
using CPP.Data.Business.Returns;
using CPP.Data.Business.Roles;
using CPP.Data.Business.Security;
using CPP.Data.Business.Sessions;
using CPP.Data.Business.ShipmentQueues;
using CPP.Data.Business.Shipments;
using CPP.Data.Business.ShippedOrders;
using CPP.Data.Business.Tasks;
using CPP.Data.Business.Users;
using CPP.Data.DB;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CPP.Data
{
    public static partial class DataInit
    {
        public static IServiceCollection AddDb(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddSingleton(provider =>
            {
                var optionsBuilder = new DbContextOptionsBuilder<CPPContext>();
                optionsBuilder.UseSqlServer(
                    configuration["Database:Connection"],
                    sqlServerOptions => sqlServerOptions.CommandTimeout(1800));
                optionsBuilder.UseLoggerFactory(provider.GetRequiredService<ILoggerFactory>());
                optionsBuilder.EnableSensitiveDataLogging();
                optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);

                return optionsBuilder.Options;
            });

            services.AddScoped<LookupsRepo>();
            services.AddScoped<CustomerRepo>();
            services.AddScoped<UserRepo>();
            services.AddScoped<RoleRepo>();
            services.AddScoped<SecurityRepo>();
            services.AddScoped<ItemRepo>();
            services.AddScoped<ItemGroupRepo>();
            services.AddScoped<AutoItemRepo>();
            services.AddScoped<ReturnRepo>();
            services.AddScoped<SessionRepo>();
            services.AddScoped<LocationRepo>();
            services.AddScoped<TaskRepo>();
            services.AddScoped<ShippedOrderRepo>();
            services.AddScoped<ShipmentRepo>();
            services.AddScoped<ShipmentQueueRepo>();
            services.AddScoped<CustomerLoginRepo>();
            services.AddScoped<MultiOrderItemRepo>();
            services.AddScoped<MultiOrderAutoItemRepo>();
            services.AddScoped<MultiOrderRepo>();
            services.AddScoped<BillingRepo>();
            services.AddScoped<PricingRepo>();
            services.AddScoped<NetSuiteRepo>();
            services.AddScoped<PDFShipmentRepo>();
            services.AddScoped<CustomerEmployeePDFRepo>();
            services.AddScoped<BillingTermRepo>();
            services.AddSingleton<EmailLogRepo>();
            services.AddSingleton<NotificationHistoryRepo>();
            services.AddSingleton<AddressGroupRepo>();

            services.AddScoped<IDataService, DataService>();

            return services;
        }
    }
}
