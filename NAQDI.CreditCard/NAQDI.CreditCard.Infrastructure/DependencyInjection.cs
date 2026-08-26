using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NAQDI.CreditCard.Core;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Core.Helpers;
using NAQDI.CreditCard.Core.Inegration.Funding; 
using NAQDI.CreditCard.Core.Notifications;
using NAQDI.CreditCard.Core.Repositories.Base;
using NAQDI.CreditCard.Core.Repositories.CreditCard;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Approval;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Funding;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Inquiry;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Lookups;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Notifications;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Users;
using NAQDI.CreditCard.Core.UnitOfWork;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Helpers;
using NAQDI.CreditCard.Infrastructure.Integration.Funding; 
using NAQDI.CreditCard.Infrastructure.Notifications;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Approval;
using NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Funding;
using NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Inquiry;
using NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Notification;
using NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Users;
using NAQDI.CreditCard.Infrastructure.UnitOfWork;

namespace NAQDI.CreditCard.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddNaqdiContextDependencyInjection(this IServiceCollection services, AppSettingsConfiguration settings)
        {
            //configure LogCreditCard DB
            services.AddDbContext<NaqdiCreditCardLogContext>(optionsAction:
                (DbContextOptionsBuilder m) => m.UseSqlServer(settings.ConnectionStrings.NaqdiCreditCardLogDb));

            // For CreditCard
            services.AddDbContext<NaqdiCreditCardContext>(
                m => m.UseSqlServer(settings.ConnectionStrings.NaqdiCreditCardDb));
            services.AddScoped<GlobalInfo>();
            return services;
        }

        public static IServiceCollection AddNaqdiContextDependencyInjectionSinglton(this IServiceCollection services, AppSettingsConfiguration settings)
        {
            //configure LogCreditCard DB
            services.AddDbContext<NaqdiCreditCardLogContext>(optionsAction:
                (DbContextOptionsBuilder m) => m.UseSqlServer(settings.ConnectionStrings.NaqdiCreditCardLogDb),
                ServiceLifetime.Singleton);

            // For CreditCard
            services.AddDbContext<NaqdiCreditCardContext>(
                m => m.UseSqlServer(settings.ConnectionStrings.NaqdiCreditCardDb),
                ServiceLifetime.Singleton);
            services.AddSingleton<GlobalInfo>();
            return services;
        }

        public static IServiceCollection AddNaqdiInfrastructureDependencyInjection(this IServiceCollection services, AppSettingsConfiguration settings)
        {
            
            // Overwrite the default password complixity
            services.Configure<IdentityOptions>(option => {
                option.Password.RequiredLength = 6;
                option.Password.RequireUppercase = false;
                option.Password.RequireLowercase = false;
                option.Password.RequireDigit = false;
                option.Password.RequireNonAlphanumeric = false;
                option.User.RequireUniqueEmail = false;
            }
            );

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped(typeof(IRepositoryLog<>), typeof(RepositoryLog<>));


            services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
            services.AddScoped<IUnitOfWorkLog, UnitOfWorkLog>();

            services.AddScoped<IInquiryRequestRepository, InquiryRequestRepository>();
            services.AddScoped<IFundingRequestAttachmentRepository, FundingRequestAttachmentRepository>();
            services.AddScoped<IFundingRequestRepository, FundingRequestRepository>();
            services.AddScoped<IFundingResponseAttachmentRepository, FundingResponseAttachmentRepository>();
            services.AddScoped<IFundingResponseRepository, FundingResponseRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IApprovementQueueRepository , ApprovementQueueRepository>();
            services.AddScoped<IFundingFeesRepository, FundingFeesRepository>();
            services.AddScoped<IProviderNotificationCredentialRepository, ProviderNotificationCredentialRepository>();
            services.AddScoped<IAttachmentNotificationRequestRepository, AttachmentNotificationRequestRepository>();
            services.AddScoped<IAttachmentToUploadRepository, AttachmentToUploadRepository>();
            services.AddScoped<IInitialFundingRequestRepository, InitialFundingRequestRepository>();
            services.AddScoped<IUserCreditCardRepository, UserCreditCardRepository>();
            services.AddScoped<IFinalApprovalRequestAttachmentRepository, FinalApprovalRequestAttachmentRepository>();
            services.AddScoped<IFinalApprovalRequestRepository, FinalApprovalRequestRepository>();
             services.AddScoped<IFinalApprovalResponseRepository, FinalApprovalResponseRepository>();
            services.AddScoped<IRequestedProviderAttachmentRepository, RequestedProviderAttachmentRepository>();
            services.AddScoped<ISignedLoanContractAttachmentRepository, SignedLoanContractAttachmentRepository>();
             services.AddScoped<IInvoiceRepository, InvoiceRepository>();
            services.AddScoped<IInvoiceFileRepository, InvoiceFileRepository>();
            services.AddScoped<INationalityRepository, NationalityRepository>();
            services.AddScoped<INotificationContext, NotificationContext>(); 
            services.AddScoped<IHttpClient, HttpClient>(); 
            services.AddScoped<IUtilities, Utilities>();
            services.AddScoped<IFundingProviderFactory, FundingProviderFactory>();
            services.AddScoped<IFundingProviderLogFactory, FundingProviderLogFactory>();
            services.AddScoped<IAgreementRepository, AgreementRepository>();


            services.AddScoped(typeof(ICacheHandler<>), typeof(CacheHandler<>));
            services.AddStackExchangeRedisCache(options => {
                options.Configuration = "127.0.0.1:6379";
            });

            services.AddScoped(typeof(IPasswordHasher<>), typeof(PasswordHasher<>)); 
            //services.AddScoped<UserOTPMapping>();
            return services;
        }

      
    }
}
