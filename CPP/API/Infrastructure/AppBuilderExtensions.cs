using CPP.Data;
using CPP.Data.Business.Logs;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace CPP.API.Infrastructure
{
    internal static class AppBuilderExtensions
    {
        public static IApplicationBuilder InitEmailService(this IApplicationBuilder app)
        {
            var emailService = app.ApplicationServices.GetRequiredService<IEmailService>();
            var emailLogRepo = app.ApplicationServices.GetRequiredService<EmailLogRepo>();
            emailService.EmailSent += async (_, e) =>
            {
                await emailLogRepo.CreateFromSendEmail(e);
            };

            return app;
        }
    }
}
