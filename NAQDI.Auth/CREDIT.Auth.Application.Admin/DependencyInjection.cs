using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Core;
using CREDIT.Core.Entities.Notifications;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.Services.UserEligibility;
using CREDIT.Integration.Application.Services;
using CREDIT.Integration.Application.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using Refit;
using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;

namespace CREDIT.Auth.Application.Admin
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAuthAdminDependencyInjection(this IServiceCollection services, AuthAppSettingsConfiguration config)
        {

            services.AddRefitClient<IEmailNotification>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.SystemUrl.SendEmail))
                .AddHttpMessageHandler<IntegrationHeaderHandler>()
                .AddStandardResilienceHandler(ResilienceStrategy());

            services.AddMediatR(cf => cf.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

            return services;
        }

        private static Action<HttpStandardResilienceOptions> ResilienceStrategy()
        {
            return builder =>
            {
                builder.Retry = new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 4,
                    Delay = TimeSpan.FromSeconds(4),
                    UseJitter = true,
                    BackoffType = DelayBackoffType.Exponential
                };

                builder.TotalRequestTimeout = new HttpTimeoutStrategyOptions { Timeout = TimeSpan.FromSeconds(30) };
            };
        }
    }
}
