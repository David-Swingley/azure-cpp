using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using CPP.Data;
using CPP.Data.Business.App;
using CPP.Data.Business.Tasks;

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CPP.API.Services.ScheduledTasks
{
    internal class ScheduledTaskService : BackgroundService
    {
        private readonly ILogger<ScheduledTaskService> _logger;
        private readonly IServiceProvider _services;
        private readonly IWebHostEnvironment _env;

        public ScheduledTaskService(
            ILogger<ScheduledTaskService> logger,
            IServiceProvider services,
            IWebHostEnvironment env)
        {
            _logger = logger;
            _services = services;
            _env = env;
        }

        public override Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogWarning($"{nameof(ScheduledTaskService)} is stopping");

            return base.StopAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation($"{nameof(ScheduledTaskService)} is running");

            bool isDevelopment = _env.IsDevelopment();

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    if (!EnvironmentHelper.IsMaintenanceMode())
                    {
                        await Process(isDevelopment);
                    }
                    else
                    {
                        _logger.LogWarning(
                            $"{nameof(ScheduledTaskService)} is in maintenance mode, skip processing...");
                    }

                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    _logger.LogWarning($"{nameof(ScheduledTaskService)} cancelled");

                    break;
                }
                catch (Exception e)
                {
                    _logger.LogError(e, $"{nameof(ScheduledTaskService)} error - {e.Message}");
                }
            }

            _logger.LogWarning($"{nameof(ScheduledTaskService)} is being stopped");
        }

        private async Task Process(bool isDevelopment)
        {
            using var scope = _services.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<IDataService>();
            List<ScheduledTask> tasks = await db.Tasks.GetTasks(isDevelopment);
            if (tasks.Count == 0)
            {
                return;
            }

            _logger.LogDebug(
                $"{nameof(ScheduledTaskService)} is going to process {tasks.Count} tasks");

            await Task.WhenAll(tasks.Select(t => db.Tasks.RunTask(t.APIMethod)));
        }
    }
}
