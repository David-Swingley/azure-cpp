using System;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CPP.Data
{
    public static partial class DataInit
    {
        public static IServiceCollection AddEmailService(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<EmailServiceOptions>(options =>
            {
                options.SmtpHost = configuration["Email:Host"];
                options.SmtpPort = Convert.ToInt32(configuration["Email:Port"]);
                options.Username = configuration["Email:Username"];
                options.Password = configuration["Email:Password"];
                options.DefaultFrom = configuration["Email:DefaultFrom"];
                options.DefaultTo = configuration["Email:DefaultTo"];
                options.ErrorEmail = configuration["Email:ErrorEmail"];
            });
            services.AddSingleton<IEmailService, EmailService>();

            return services;
        }

        public static IServiceCollection AddPDFService(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<PDFServiceOptions>(options =>
            {
                options.TempFolder = configuration["PDF:TempFolder"];
                options.ServiceURL = configuration["PDF:ServiceURL"];
            });
            services.AddSingleton<IPDFService, PDFService>();

            return services;
        }
    }
}
