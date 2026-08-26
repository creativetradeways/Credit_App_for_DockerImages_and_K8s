using Microsoft.Extensions.DependencyInjection;
using CREDIT.Core;
using CREDIT.Application.Calculators.BasicCalculator.Services;

namespace CREDIT.PersonalLoan.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationCalculatorDependencyInjection(this IServiceCollection services, AppSettingsConfiguration config)
        {
            services.AddMediatR(cf => cf.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
			services.AddScoped<FinanceCalculatorService>();

			return services;
        }
    }
}
