using Credit.Dashboard.Application.Validators;
using CREDIT.Application.Contract.Services;
using CREDIT.Application.Contract.Services.Interface;
using CREDIT.Core;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.Notifications;
using CREDIT.Infrastructure.Notifications;
using CREDIT.Integeration.Application.Providers.Funding;
using Microsoft.Extensions.DependencyInjection;

namespace Credit.Dashboard.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCreditDashboardApplicationDependencyInjection(this IServiceCollection services, AppSettingsConfiguration config)
        {
            services.AddMediatR(cf => cf.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
            //services.AddScoped<IEmailNotification, EmailNotification>();
            services.AddScoped<ICommissionCalculator, CommissionCalculator>();
            services.AddScoped<ApprovementQueueValidator>();
            services.AddScoped<IFundingProviderFactory, FundingProviderFactory>();
            services.AddSingleton(config);
            return services;
        }
    }
}
