using Microsoft.Extensions.DependencyInjection;
using CREDIT.Application.Services.UseCases;
using CREDIT.Auth.Application.Services;
using CREDIT.Core;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.Services.UserEligibility;
using CREDIT.CreditCard.Application.Services.UseCases;
using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Infrastructure.Service;
using CREDIT.Core.Services;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Application.Services.Email;
using CREDIT.Integeration.Application.Providers.Funding;

namespace CREDIT.CreditCard.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddNaqdiApplicationDependencyInjection(this IServiceCollection services, AppSettingsConfiguration config)
        {
            services.AddSingleton(config);
            //
            services.AddScoped<IUserEligibility, UserEligibility>();
             
            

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
 
            //services.AddScoped<IEmailNotification, Infrastructure.Notifications.EmailNotification>();
            //services.AddScoped<ISmsNotification, Infrastructure.Notifications.SmsNotification>();
            services.AddTransient<IMailCreator, MailCreator>();

            return services;
        }

      
    }
}
