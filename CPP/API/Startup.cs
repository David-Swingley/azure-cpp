using System.Text.Json;

using CPP.API.Helper;
using CPP.API.Infrastructure;
using CPP.API.Services.ScheduledTasks;
using CPP.Data;
using CPP.Data.Business.App;
using CPP.Data.Business.Cache;
using CPP.Data.Business.Downloads;
using CPP.Data.Business.Uploads;
using CPP.Data.DB;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;

namespace CPP.API
{
    public class Startup
    {
        private readonly IConfiguration _configuration;

        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddApplicationInsightsTelemetry();

            services.AddDistributedMemoryCache();

            services.AddDb(_configuration);
            services.AddEmailService(_configuration);
            services.AddPDFService(_configuration);

            services.AddAfterShip(_configuration);
            services.AddNetSuite(_configuration);
            services.AddShipments(_configuration);

            services.AddInternal(_configuration);

            services.Configure<UploadServiceOptions>(
                _configuration.GetSection(UploadServiceOptions.SectionKey));
            services.AddTransient<IUploadService, UploadService>();

            services.Configure<DownloadServiceOptions>(
                _configuration.GetSection(DownloadServiceOptions.SectionKey));
            services.AddTransient<IDownloadService, DownloadService>();

            services.AddHostedService<ScheduledTaskService>();

            services.AddCors();

            services.AddControllers()
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
                    options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
                });

            services.AddAuthentication(options => {
                options.DefaultForbidScheme = "forbidScheme";
                options.AddScheme<ForbidHandler>("forbidScheme", "forbidScheme");
            });

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "CPP API", Version = "v1" });
            });

            services.ConfigureSwaggerGen(options =>
            {
                options.CustomSchemaIds(x => x.FullName);
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            CacheHelper.Init(
                app.ApplicationServices.GetRequiredService<DbContextOptions<CPPContext>>(),
                app.ApplicationServices.GetRequiredService<IDistributedCache>());

            app.InitEmailService();

            app.UseCors(builder => builder
                .WithOrigins(_configuration.GetSection("CORS:Allowed").Get<string[]>())
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials());

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();

                app.UseSwagger(c =>
                {
                    c.RouteTemplate = "docs/{documentName}/swagger.json";
                });

                app.UseSwaggerUI(c =>
                {
                    c.RoutePrefix = "docs";
                    c.DocumentTitle = "CPP API Documentation";
                    c.SwaggerEndpoint("/docs/v1/swagger.json", "CPP API V1");
                });
            }
            else
            {
                app.UseHsts();

                app.UseExceptionHandler(a => a.Run(async context =>
                {
                    var error = context.Features.Get<IExceptionHandlerFeature>().Error;

                    var problem = new CPPProblemDetails
                    {
                        Title = error.Message,
                        Status = context.Response.StatusCode,
                        TraceId = context.TraceIdentifier,
                        Detail = error.InnerException?.Message,
                        StackTrace = error.ToString()
                    };

                    await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
                }));
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.Use(async (ctx, next) =>
            {
                ctx.Request.EnableBuffering();

                if (ctx.Request.Path == "/")
                {
                    ctx.Response.StatusCode = 200;
                    ctx.Response.ContentType = "text/plain";

                    await ctx.Response.WriteAsync("online");
                    return;
                }

                if (string.Equals(ctx.Request.Path, "/environment"))
                {
                    ctx.Response.StatusCode = 200;
                    ctx.Response.ContentType = "text/plain";

                    await ctx.Response.WriteAsync(
                        $"MAINTENANCE_MODE = {EnvironmentHelper.IsMaintenanceMode()}");
                    return;
                }

                await next();
            });

            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
