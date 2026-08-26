using CREDIT.Auth.Application.Services;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Core;
using CREDIT.Core.Entities.NQDI.Integration;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.Services;
using CREDIT.Core.Services.UserEligibility;
using CREDIT.Infrastructure.Service;
using CREDIT.Integeration.Application.Providers.Funding;
using CREDIT.Integration.Application.Services.Email;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Infrastructure.Integration.Elm;
using CREDIT.PersonalLoan.Application.Services.UseCases;
using Microsoft.Extensions.DependencyInjection;
using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;
namespace CREDIT.PersonalLoan.Application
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
            services.AddScoped<IAccountCreationService, AccountCreationService>();
            services.AddScoped<IUserService, UserService>();

            //services.AddScoped<IFundingProvider, FundingProvider>();
            services.AddScoped<IFundingProviderFactory, FundingProviderFactory>();
            services.AddScoped<IFundingProviderLogFactory, FundingProviderLogFactory>();
            services.AddScoped<IYakeenClient, CREDIT.Integration.Infrastructure.Integration.Elm.YakeenClient>();

            services.AddScoped(typeof(Application.Services.UseCases.IService<,,>), typeof(Application.Services.BaseService<,,>));
            services.AddScoped(typeof(Application.Services.UseCases.ILogService<>), typeof(Application.Services.LogService<>));
            //services.AddScoped(typeof(IFileService), typeof(Application.Services.FileService));
			//services.AddScoped<IIBANClarificationService, IBANClarificationService>();

            //services.AddScoped<IEmailNotification, Infrastructure.Notifications.EmailNotification>();
            //services.AddScoped<ISmsNotification, Infrastructure.Notifications.SmsNotification>();
            services.AddTransient<IMailCreator, MailCreator>();


            return services;
        }
    }
}
