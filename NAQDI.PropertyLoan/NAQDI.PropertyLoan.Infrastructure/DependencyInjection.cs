using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Sayarah;
using NAQDI.PropertyLoan.Core;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Core.Helpers;
using NAQDI.PropertyLoan.Core.Inegration.Aqar;
using NAQDI.PropertyLoan.Core.Inegration.Funding; 
using NAQDI.PropertyLoan.Core.Notifications;
using NAQDI.PropertyLoan.Core.Repositories.Base;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Aqar;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.AccountCreation;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Approval;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Funding;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Inquiry;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Lookups;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Notifications;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Users;
using NAQDI.PropertyLoan.Core.UnitOfWork;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Helpers;
using NAQDI.PropertyLoan.Infrastructure.Integration.Aqar;
using NAQDI.PropertyLoan.Infrastructure.Integration.Funding; 
using NAQDI.PropertyLoan.Infrastructure.Notifications;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.AccountCreation;
using NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Aqar;
using NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Approval;
using NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Funding;
using NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Inquiry;
using NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Notification;
using NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Users;
using NAQDI.PropertyLoan.Infrastructure.UnitOfWork;
using NAQDI.PropertyLoan.Core.Inegration.Wathq;
using NAQDI.PropertyLoan.Infrastructure.Integration.Wathq;

namespace NAQDI.PropertyLoan.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddNaqdiContextDependencyInjection(this IServiceCollection services, AppSettingsConfiguration settings)
        {
            //configure LogPropertyLoan DB
            services.AddDbContext<NaqdiPropertyLoanLogContext>(optionsAction:
                (DbContextOptionsBuilder m) => m.UseSqlServer(settings.ConnectionStrings.NaqdiPropertyLoanLogDb));

            // For PropertyLoan
            services.AddDbContext<NaqdiPropertyLoanContext>(
                m => m.UseSqlServer(settings.ConnectionStrings.NaqdiPropertyLoanDb));
            services.AddScoped<GlobalInfo>();

            return services;
        }

        public static IServiceCollection AddNaqdiContextDependencyInjectionSinglton(this IServiceCollection services, AppSettingsConfiguration settings)
        {
            //configure LogPropertyLoan DB
            services.AddDbContext<NaqdiPropertyLoanLogContext>(optionsAction:
                (DbContextOptionsBuilder m) => m.UseSqlServer(settings.ConnectionStrings.NaqdiPropertyLoanLogDb),
                ServiceLifetime.Singleton);

            // For PropertyLoan
            services.AddDbContext<NaqdiPropertyLoanContext>(
                m => m.UseSqlServer(settings.ConnectionStrings.NaqdiPropertyLoanDb),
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
            services.AddScoped<IFundingIbanRepository, FundingIbanRepository>();
            services.AddScoped<IProviderNotificationCredentialRepository, ProviderNotificationCredentialRepository>();

            services.AddScoped<IAttachmentNotificationRequestRepository, AttachmentNotificationRequestRepository>();
            services.AddScoped<IAttachmentToUploadRepository, AttachmentToUploadRepository>();


            services.AddScoped<IInitialFundingRequestRepository, InitialFundingRequestRepository>();
            services.AddScoped<IUserLoanRepository, UserLoanRepository>();
            services.AddScoped<IFinalApprovalRequestAttachmentRepository, FinalApprovalRequestAttachmentRepository>();
            services.AddScoped<IFinalApprovalRequestRepository, FinalApprovalRequestRepository>();
            services.AddScoped<IFinalApprovalResponseRepository, FinalApprovalResponseRepository>();
            services.AddScoped<IRequestedProviderAttachmentRepository, RequestedProviderAttachmentRepository>();
            services.AddScoped<ISignedLoanContractAttachmentRepository, SignedLoanContractAttachmentRepository>();
            services.AddScoped<IInvoiceRepository, InvoiceRepository>();
            services.AddScoped<IInvoiceFileRepository, InvoiceFileRepository>();
            services.AddScoped<IAqarDetailRepository, AqarDetailRepository>();
            services.AddScoped<IAqarRequestRepository, AqarRequestRepository>();
            services.AddScoped<IAqarResponseRepository, AqarResponseRepository>();
            services.AddScoped<IAqarDetailRepository, AqarDetailRepository>();

            services.AddScoped<IAqarInegrationService, AqarInegrationService>();
            services.AddScoped<IWatheqInegrationService, WatheqInegrationService>();




            services.AddScoped<INotificationContext, NotificationContext>(); 
            services.AddScoped<IHttpClient, HttpClient>(); 
            services.AddScoped<IUtilities, Utilities>();
			services.AddScoped<IAccountCreationRequestRepository, AccountCreationRequestRepository>();
			services.AddScoped<IAccountCreationResponseRepository, AccountCreationResponseRepository>();
			services.AddScoped<IAccountActivationNotificationResponseRepository, AccountActivationNotificationResponseRepository>();
			services.AddScoped<IAccountActivationNotificationRequestRepository, AccountActivationNotificationRequestRepository>();


			//services.AddScoped<IFundingProvider, FundingProvider>();
			services.AddScoped<IFundingProviderFactory, FundingProviderFactory>();
            services.AddScoped<IFundingProviderLogFactory, FundingProviderLogFactory>();
            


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
