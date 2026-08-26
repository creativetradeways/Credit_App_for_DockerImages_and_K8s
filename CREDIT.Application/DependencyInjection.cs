using CREDIT.Core;
using Microsoft.Extensions.DependencyInjection;

namespace CREDIT.Application
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddLookupServices(this IServiceCollection services, AppSettingsConfiguration config)
		{
			services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

			return services;
		}
	}
}
