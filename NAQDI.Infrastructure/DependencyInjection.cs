using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CREDIT.Core;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.Notifications;
using CREDIT.Core.Repositories.Base;
using CREDIT.Core.Repositories;
using CREDIT.Core.Repositories.AccountCreation;
using CREDIT.Core.Repositories.Approval;
using CREDIT.Core.Repositories.Funding;
using CREDIT.Core.Repositories.Inquiry;
using CREDIT.Core.Repositories.Lookups;
using CREDIT.Core.Repositories.Notifications;
using CREDIT.Core.Repositories.Users;
using CREDIT.Core.UnitOfWork;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Helpers;
using CREDIT.Infrastructure.Notifications;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.Infrastructure.Repositories.AccountCreation;
using CREDIT.Infrastructure.Repositories.Approval;
using CREDIT.Infrastructure.Repositories.Funding;
using CREDIT.Infrastructure.Repositories.Inquiry;
using CREDIT.Infrastructure.Repositories.Notification;
using CREDIT.Infrastructure.Repositories.Users;
using CREDIT.Infrastructure.UnitOfWork;
using CREDIT.Core.Inegration.Sayarah;
using CREDIT.Infrastructure.Integration.Sayarah;
using CREDIT.Core.Inegration.Akar;
using CREDIT.Infrastructure.Integration.Akar;
using CREDIT.Infrastructure.Integration.Watheq;
using Refit;
using System;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using StackExchange.Redis;
using CREDIT.Core.Repositories.Sayarah;
using CREDIT.Core.Repositories.Akar;
using CREDIT.Core.Repositories.Providers;
using CREDIT.Infrastructure.Repositories.Akar;
using CREDIT.Infrastructure.Repositories.Sayarah;
using CREDIT.Infrastructure.Repositories.Lookups;
using CREDIT.Infrastructure.Repositories.Providers;

namespace CREDIT.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddNaqdiContextDependencyInjection(this IServiceCollection services, AppSettingsConfiguration settings)
        {
            services.AddDbContext<NaqdiLogContext>(optionsAction: (DbContextOptionsBuilder m) => m.UseSqlServer(settings.ConnectionStrings.NAQDILogDB));
            services.AddDbContext<NaqdiContext>(m => m.UseSqlServer(settings.ConnectionStrings.NAQDIDB));
            services.AddScoped<GlobalInfo>();
            return services;
        }


        public static IServiceCollection AddNaqdiInfrastructureDependencyInjection(this IServiceCollection services, AppSettingsConfiguration settings)
        {

            // Overwrite the default password complixity
            services.Configure<IdentityOptions>(option =>
            {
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


            #region Prv
            services.AddScoped<IProviderRepository, ProviderRepository>();
            services.AddScoped<IProviderForbiddenCountriesRepository, ProviderForbiddenCountryRepository>();
            services.AddScoped<ICreditAssessmentRepository, CreditAssessmentRepository>();
            services.AddScoped<ICreditAssessmentJobSectorRepository, CreditAssessmentJobSectorRepository>();
            services.AddScoped<ICreditAssessmentJobSectorRepository, CreditAssessmentJobSectorRepository>();
            services.AddScoped<IRacCriteriaRepository, RacCriteriaRepository>();
            services.AddScoped<IRacCriteriaVersionRepository, RacCriteriaVersionRepository>();
            services.AddScoped<IUserRacEvaluationRepository, UserRacEvaluationRepository>();
            services.AddScoped<ICalculatorSettingsRepository, CalculatorSettingsRepository>();
            services.AddScoped<IProviderCommissionRepository, ProviderCommissionRepository>();
            #endregion

            #region Inq

            services.AddScoped<IInquiryRequestRepository, InquiryRequestRepository>();
            services.AddScoped<IFundingRequestAttachmentRepository, FundingRequestAttachmentRepository>();
            #endregion

            #region Fnd
            services.AddScoped<IInitialFundingRequestRepository, InitialFundingRequestRepository>();
            services.AddScoped<IFundingRequestRepository, FundingRequestRepository>();
            services.AddScoped<IFundingResponseAttachmentRepository, FundingResponseAttachmentRepository>();
            services.AddScoped<IFundingResponseRepository, FundingResponseRepository>(); 
            #endregion

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IFundingIbanRepository, FundingIbanRepository>();
            services.AddScoped<IProviderNotificationCredentialRepository, ProviderNotificationCredentialRepository>();
            services.AddScoped<IAttachmentNotificationRequestRepository, AttachmentNotificationRequestRepository>();
            services.AddScoped<IAttachmentToUploadRepository, AttachmentToUploadRepository>();

            #region Aprv
            services.AddScoped<IAgreementRepository, AgreementRepository>();
            services.AddScoped<IApprovementQueueRepository, ApprovementQueueRepository>();
            services.AddScoped<IUserLoanRepository, UserLoanRepository>();
            services.AddScoped<IFinalApprovalRequestAttachmentRepository, FinalApprovalRequestAttachmentRepository>();
            services.AddScoped<IFinalApprovalRequestRepository, FinalApprovalRequestRepository>();
            services.AddScoped<IFinalApprovalResponseRepository, FinalApprovalResponseRepository>();
            services.AddScoped<ISignedLoanContractAttachmentRepository, SignedLoanContractAttachmentRepository>();
            services.AddScoped<IInvoiceRepository, InvoiceRepository>();
            services.AddScoped<IInvoiceFileRepository, InvoiceFileRepository>(); 
            #endregion

            services.AddScoped<IRequestedProviderAttachmentRepository, RequestedProviderAttachmentRepository>();
            
            #region Lkp

            services.AddScoped<IJobSectorRepository, JobSectorRepository>();
            services.AddScoped<IMilitaryJobTitleRepository, MilitaryJobTitleRepository>();
            services.AddScoped<IProductTypeRepository, ProductTypeRepository>();
            services.AddScoped<IClientIdTypeRepository, ClientIdTypeRepository>();
            services.AddScoped<INationalityRepository, NationalityRepository>(); 
            #endregion

            services.AddScoped<IUserCreditCardRepository, UserCreditCardRepository>();
            services.AddScoped<IFundingFeesRepository, FundingFeesRepository>();

            //services.AddScoped<IEmailNotification, EmailNotification>();         
            //services.AddScoped<ISmsNotification, SmsNotification>();
            services.AddScoped<INotificationContext, NotificationContext>();
            
            services.AddScoped<IHttpClient, HttpClient>();
            
            services.AddTransient<IntegrationHeaderHandler>();
            services.AddRefitClient<IEmailNotification>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(settings.SystemUrl.SendEmail))
                .AddHttpMessageHandler<IntegrationHeaderHandler>()
                .AddStandardResilienceHandler(ResilienceStrategy());

            services.AddRefitClient<ISmsNotification>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(settings.SystemUrl.SendSms))
                .AddHttpMessageHandler<IntegrationHeaderHandler>()
                .AddStandardResilienceHandler(ResilienceStrategy());


            services.AddScoped<IUtilities, Utilities>();
            services.AddScoped<IAccountCreationRequestRepository, AccountCreationRequestRepository>();
            services.AddScoped<IAccountCreationResponseRepository, AccountCreationResponseRepository>();
            services.AddScoped<IAccountActivationNotificationResponseRepository, AccountActivationNotificationResponseRepository>();
            services.AddScoped<IAccountActivationNotificationRequestRepository, AccountActivationNotificationRequestRepository>();
            //services.AddScoped<IFundingProviderFactory, FundingProviderFactory>();
            //services.AddScoped<IFundingProviderLogFactory, FundingProviderLogFactory>();
            
            #region Vcl

            services.AddScoped<IAdditionalDriverRepository, AdditionalDriverRepository>();
            services.AddScoped<IUserVehcileRepository, UserVehcileRepository>();
            services.AddScoped<IVehicleModelRepository, VehicleModelRepository>();
            services.AddScoped<IVehicleMakerRepository, VehicleMakerRepository>();
            services.AddScoped<IVehicleSupplierRepository, VehicleSupplierRepository>();
            services.AddScoped<IVehicleMarketPlaceRepository, VehicleMarketPlaceRepository>();
            services.AddScoped<IVehicleDetailRepository, VehicleDetailRepository>();
            services.AddScoped<IVehicleSpecificationRepository, VehicleSpecificationlRepository>();
            services.AddScoped<ISayarahResponseRepository, SayarahResponseRepository>();
            services.AddScoped<ISayarahRequestRepository, SayarahRequestRepository>();
            services.AddScoped<ISayarahInegrationService, SayarahInegrationService>();
            #endregion

            #region Prp

            services.AddScoped<IAqarDetailRepository, AqarDetailRepository>();
            services.AddScoped<IAqarRequestRepository, AqarRequestRepository>();
            services.AddScoped<IAqarResponseRepository, AqarResponseRepository>();
            services.AddScoped<IAqarInegrationService, AqarInegrationService>();
            services.AddScoped<IWatheqInegrationService, WatheqInegrationService>(); 
            #endregion



            services.AddScoped<INotificationContext, NotificationContext>();
            services.AddScoped<IHttpClient, HttpClient>();
            //services.AddRefitClient<>()
            //    .ConfigureHttpClient(c => c.BaseAddress = new Uri(settings.SayarahSettings.BaseUrl)));

            services.AddScoped<IUtilities, Utilities>();
            //services.AddScoped<IFundingProvider, FundingProvider>();

            //services.AddScoped<IFundingProviderFactory, FundingProviderFactory>();
            //services.AddScoped<IFundingProviderLogFactory, FundingProviderLogFactory>();

            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var options = ConfigurationOptions.Parse(settings.RedisSettings.ConnectionString);
                options.AbortOnConnectFail = false; // Don't throw an exception on startup if Redis is unavailable
                return ConnectionMultiplexer.Connect(options);
            });
            services.AddScoped(typeof(IRedisCacheService<>), typeof(RedisCacheService<>));
            
            //services.AddSingleton<IConnectionMultiplexer>(sp =>
            //{
            //	return ConnectionMultiplexer.Connect(settings.RedisSettings.ConnectionString);
            //});

            //services.AddScoped(typeof(ICacheHandler<>), typeof(CacheHandler<>));

            //services.AddStackExchangeRedisCache(options =>
            //{
            //    options.Configuration = settings.RedisSettings.ConnectionString;
            //});

            services.AddScoped(typeof(IPasswordHasher<>), typeof(PasswordHasher<>));
            services.AddScoped<IPdfGeneration, PdfGeneration>();
            
            return services;
        }
        private static Action<HttpStandardResilienceOptions> ResilienceStrategy()
        {
            return builder =>
            {
                builder.Retry = new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 4,
                    Delay = TimeSpan.FromSeconds(4),
                    UseJitter = true,
                    BackoffType = DelayBackoffType.Exponential
                };

                builder.TotalRequestTimeout = new HttpTimeoutStrategyOptions { Timeout = TimeSpan.FromSeconds(30) };
            };
        }
    }
}
