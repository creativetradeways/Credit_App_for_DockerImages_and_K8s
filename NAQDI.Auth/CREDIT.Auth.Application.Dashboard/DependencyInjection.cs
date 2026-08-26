using Microsoft.Extensions.DependencyInjection;
using CREDIT.Auth.Application.Services;
using CREDIT.Auth.Core;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Infrastructure.Helpers;

namespace CREDIT.Dashboard.Auth.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDashboardAuthApplicationDependencyInjection(this IServiceCollection services, AuthAppSettingsConfiguration config)
        {
            services.AddSingleton(config);
            services.AddMediatR(cf => cf.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

            services.AddScoped<IAuthOtpService, AuthOtpService>();     
            services.AddScoped(typeof(IService<,,>), typeof(BaseService<,,>));
            services.AddScoped(typeof(ILogService<>), typeof(LogService<>));
           
            
            services.AddScoped<IUserPasswordService, UserPasswordService>(); 
            //services.AddScoped<IAuthEmailNotification, AuthEmailNotification>();
            //services.AddScoped<IAuthSmsNotification, AuthSmsNotification>();
            return services;
        }


        public static IServiceCollection AddDashboardAuthApplicationDependencyInjectionSingleton(this IServiceCollection services, AuthAppSettingsConfiguration config)
        {
            services.AddSingleton(config);

            services.AddSingleton(typeof(IService<,,>), typeof(BaseService<,,>));
            services.AddSingleton(typeof(ILogService<>), typeof(LogService<>));  

            return services;
        }


    }
}
