using CREDIT.Application.Contract.Services;
using CREDIT.Application.Contract.Services.Interface;
using CREDIT.Core;
using Microsoft.Extensions.DependencyInjection;

namespace CREDIT.Application.Contract
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationContractDependencyInjection(this IServiceCollection services, AppSettingsConfiguration config)
        {
            services.AddMediatR(cf => cf.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
            services.AddScoped<ICommissionCalculator, CommissionCalculator>();
            return services;
        }
    }
}
