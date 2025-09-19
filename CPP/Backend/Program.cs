using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;

namespace CPP.Backend {
    public class Program {
        public static void Main(string[] args) {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder => {
                    webBuilder
                        .UseStartup<Startup>()
                        .ConfigureKestrel(o => {
                            o.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(30);
                            o.Limits.MaxRequestBodySize = int.MaxValue;
                        })
                        .ConfigureLogging(logging =>{
                            logging.ClearProviders();
                            logging.AddDebug();
                            logging.AddConsole();
                            logging.AddApplicationInsights();
                        });
                });
    }
}
