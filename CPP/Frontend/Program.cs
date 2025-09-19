using System;

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CPP.Frontend {
    public class Program {
        public static void Main(string[] args) {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder => {
                    webBuilder
                        .ConfigureAppConfiguration(builder =>
                        {
                            var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
                                ?.Equals("development", StringComparison.OrdinalIgnoreCase) ?? false;

                            var configRoot = isDevelopment ? "wwwroot/config" : "/config";

                            builder.AddJsonFile($"{configRoot}/canada-telecommute-posters.json", false, true);
                            builder.AddJsonFile($"{configRoot}/complete-posters.json", false, true);
                            builder.AddJsonFile($"{configRoot}/compliance-notices.json", false, true);
                            builder.AddJsonFile($"{configRoot}/federal-contractors.json", false, true);
                            builder.AddJsonFile($"{configRoot}/fill-in-posters.json", false, true);
                            builder.AddJsonFile($"{configRoot}/recommended-postings.json", false, true);
                            builder.AddJsonFile($"{configRoot}/telecommute-posters.json", false, true);
                        })
                        .UseStartup<Startup>()
                        .ConfigureLogging(logging => {
                            logging.ClearProviders();
                            logging.AddDebug();
                            logging.AddConsole();
                            logging.AddApplicationInsights();
                        });
                });
    }
}
