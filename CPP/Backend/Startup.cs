using System.Collections.Generic;

using CPP.Backend.Options;
using CPP.Backend.Services.Cache;
using CPP.Backend.Services.Sessions;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace CPP.Backend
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

            services.AddAntiforgery(options =>
            {
                options.HeaderName = "X-XSRF-TOKEN";
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            services
                .AddControllersWithViews()
#if UseRazorRuntimeCompilation
                .AddRazorRuntimeCompilation()
#endif
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
                    options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
                });

            services.AddDistributedMemoryCache();
            services.AddHttpClient();

            services
                .AddSingleton<ISessionService, SessionService>()
                .AddSingleton<ICacheService, CacheService>();

            services.Configure<ApiOptions>(
                _configuration.GetSection(ApiOptions.SectionKey));
            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = _ => false;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });
            services.Configure<RazorViewEngineOptions>(o =>
            {
                var expander = new Utilities.ViewLocationExpander();
                o.ViewLocationExpanders.Add(expander);
            });
            services.Configure<RouteOptions>(options => options.LowercaseUrls = true);
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                //app.UseExceptionHandler("/Default/Error");
                app.UseHsts();
            }

            app.UseDeveloperExceptionPage();
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            var pathMappings = _configuration.GetSection("PathMappings").Get<List<string>>();

            if (pathMappings != null)
            {
                foreach (var pathMapping in pathMappings)
                {
                    app.UseStaticFiles(new StaticFileOptions
                    {
                        RequestPath = $"/{pathMapping}",
                        FileProvider = new PhysicalFileProvider($"/{pathMapping}")
                    });
                }
            }

            app.UseRouting();

            app.UseEndpoints(endpoints => { endpoints.MapControllers(); });
        }
    }
}
