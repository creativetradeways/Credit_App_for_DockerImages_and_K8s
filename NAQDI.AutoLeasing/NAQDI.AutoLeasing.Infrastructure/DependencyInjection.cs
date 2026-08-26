using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NAQDI.AutoLeasing.Core;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Core.Helpers;
using NAQDI.AutoLeasing.Core.Inegration.Funding; 
using NAQDI.AutoLeasing.Core.Notifications;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Users;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing; 
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Funding;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Inquiry;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Notifications; 
using NAQDI.AutoLeasing.Core.UnitOfWork;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Helpers;
using NAQDI.AutoLeasing.Infrastructure.Integration.Funding; 
using NAQDI.AutoLeasing.Infrastructure.Notifications;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Funding;
using NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Inquiry;
using NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Notification;
using NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Users;
using NAQDI.AutoLeasing.Infrastructure.UnitOfWork;
using NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Sayarah;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Sayarah;
using NAQDI.AutoLeasing.Core.Inegration.Sayarah;
using NAQDI.AutoLeasing.Infrastructure.Integration.Sayarah;

namespace NAQDI.AutoLeasing.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddNaqdiContextDependencyInjection(this IServiceCollection services, AppSettingsConfiguration settings)
        {
            //configure LogAutoLeasing DB
            services.AddDbContext<NaqdiAutoLeasingLogContext>(optionsAction:
                (DbContextOptionsBuilder m) => m.UseSqlServer(settings.ConnectionStrings.NaqdiAutoLeasingLogDb));

            // For AutoLeasing
            services.AddDbContext<NaqdiAutoLeasingContext>(
                m => m.UseSqlServer(settings.ConnectionStrings.NaqdiAutoLeasingDb));
            services.AddScoped<GlobalInfo>();
            return services;
        }

        public static IServiceCollection AddNaqdiContextDependencyInjectionSinglton(this IServiceCollection services, AppSettingsConfiguration settings)
        {
            //configure LogAutoLeasing DB
            services.AddDbContext<NaqdiAutoLeasingLogContext>(optionsAction:
                (DbContextOptionsBuilder m) => m.UseSqlServer(settings.ConnectionStrings.NaqdiAutoLeasingLogDb),
                ServiceLifetime.Singleton);

            // For AutoLeasing
            services.AddDbContext<NaqdiAutoLeasingContext>(
                m => m.UseSqlServer(settings.ConnectionStrings.NaqdiAutoLeasingDb),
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
            services.AddScoped<IProviderNotificationCredentialRepository, ProviderNotificationCredentialRepository>();
            services.AddScoped<IAttachmentNotificationRequestRepository, AttachmentNotificationRequestRepository>();
            services.AddScoped<IAttachmentToUploadRepository, AttachmentToUploadRepository>();
            services.AddScoped<IAdditionalDriverRepository, AdditionalDriverRepository>();
            services.AddScoped<IInitialFundingRequestRepository, InitialFundingRequestRepository>();
            services.AddScoped<IUserVehcileRepository, UserVehcileRepository>();
            services.AddScoped<IFinalApprovalRequestAttachmentRepository, FinalApprovalRequestAttachmentRepository>();
            services.AddScoped<IFinalApprovalRequestRepository, FinalApprovalRequestRepository>();
             services.AddScoped<IFinalApprovalResponseRepository, FinalApprovalResponseRepository>();
            services.AddScoped<IRequestedProviderAttachmentRepository, RequestedProviderAttachmentRepository>();
            services.AddScoped<IVehicleModelRepository, VehicleModelRepository>();
            services.AddScoped<IVehicleMakerRepository, VehicleMakerRepository>();
            services.AddScoped<IVehicleDetailRepository, VehicleDetailRepository>();
            services.AddScoped<IVehicleSpecificationRepository, VehicleSpecificationlRepository>();
            services.AddScoped<ISayarahResponseRepository, SayarahResponseRepository>();
            services.AddScoped<ISayarahRequestRepository, SayarahRequestRepository>();
            services.AddScoped<ISignedLoanContractAttachmentRepository, SignedLoanContractAttachmentRepository>();
            services.AddScoped<IInvoiceRepository, InvoiceRepository>();
            services.AddScoped<IInvoiceFileRepository, InvoiceFileRepository>();
            services.AddScoped<INationalityRepository, NationalityRepository>();
            services.AddScoped<IAgreementRepository, AgreementRepository>();

            services.AddScoped<ISayarahInegrationService, SayarahInegrationService>();
            services.AddScoped<INotificationContext, NotificationContext>(); 
            services.AddScoped<IHttpClient, HttpClient>(); 
            services.AddScoped<IUtilities, Utilities>();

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
