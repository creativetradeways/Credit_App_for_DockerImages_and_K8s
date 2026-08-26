using Microsoft.Extensions.DependencyInjection;
using CREDIT.Auth.Application.Services;
using CREDIT.AutoLeasing.Application.Services.UseCases;
using CREDIT.Core;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.Services.UserEligibility;
using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Infrastructure.Service;
using CREDIT.Core.Services;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Application.Services.Email;
using CREDIT.Integeration.Application.Providers.Funding;

namespace CREDIT.AutoLeasing.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddNaqdiApplicationDependencyInjection(this IServiceCollection services, AppSettingsConfiguration config)
        {
            services.AddSingleton(config);
            //
            services.AddScoped<IUserEligibility, UserEligibility>();

             
            
            //services.AddTransient<IEmailNotification, Infrastructure.Notifications.EmailNotification>();
            services.AddTransient<IMailCreator, MailCreator>();
            //services.AddScoped<ISmsNotification, Infrastructure.Notifications.SmsNotification>();

            //services.AddScoped<IInquiryRequestService, InquiryRequestService>();
            //services.AddScoped<IProviderService, ProviderService>();
            //services.AddScoped<IFundingRequestService, FundingRequestService>();
            //services.AddScoped<IProfileService, ProfileService>();
            //services.AddScoped<IFinalApprovalRequestService, FinalApprovalRequestService>();
            services.AddScoped<IAuthOtpService, AuthOtpService>();
            //services.AddScoped<IAttachmentNotificationRequestService, AttachmentNotificationRequestService>();
            services.AddScoped<IUserService, UserService>();


            //services.AddScoped<IFundingProvider, FundingProvider>();
            services.AddScoped<IFundingProviderFactory, FundingProviderFactory>();
            services.AddScoped<IFundingProviderLogFactory, FundingProviderLogFactory>();
             

            services.AddScoped(typeof(Application.Services.UseCases.IService<,,>), typeof(Services.BaseService<,,>));
            services.AddScoped(typeof(Application.Services.UseCases.ILogService<>), typeof(Services.LogService<>));
            //services.AddScoped<ISayarahService, SayarahService>();

			return services;
        }

      
    }
}
