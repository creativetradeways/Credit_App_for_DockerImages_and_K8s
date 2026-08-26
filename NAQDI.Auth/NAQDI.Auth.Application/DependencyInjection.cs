using Microsoft.Extensions.DependencyInjection;
using CREDIT.Auth.Application.Services;
using CREDIT.Auth.Core;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Core.Repositories.Ticket;
using CREDIT.Auth.Infrastructure.Repositories.Ticket;
using CREDIT.Auth.Infrastructure.Notification;
using CREDIT.Auth.Infrastructure.Notification.Hubs;
using CREDIT.Auth.Application.Services.Devices.Services;


namespace CREDIT.Auth.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAuthApplicationDependencyInjection(this IServiceCollection services, AuthAppSettingsConfiguration config)
        {
            services.AddSingleton(config);
            services.AddScoped<IAuthOtpService, AuthOtpService>();     
            services.AddScoped(typeof(IService<,,>), typeof(BaseService<,,>));
            services.AddScoped(typeof(ILogService<>), typeof(LogService<>));
            services.AddScoped(typeof(IDeviceService), typeof(DeviceService));
           
            
            services.AddScoped<IUserPasswordService, UserPasswordService>();
            
            //services.AddScoped<IAuthEmailNotification, AuthEmailNotification>();
            //services.AddScoped<IAuthSmsNotification, AuthSmsNotification>();
            return services;
        }
    }
}
