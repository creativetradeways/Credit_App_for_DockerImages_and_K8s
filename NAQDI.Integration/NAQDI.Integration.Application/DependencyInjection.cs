using CREDIT.Integration.Application.Services.Dakhlee;
using CREDIT.Integration.Application.Services.Email;
using CREDIT.Integration.Application.Services.HyperPay;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Application.Services.Lean;
using CREDIT.Integration.Application.Services.MobileVerification;
using CREDIT.Integration.Application.Services.Nafath;
using CREDIT.Integration.Application.Services.Simah;
using CREDIT.Integration.Application.Services.SMS;
using CREDIT.Integration.Application.Services.Yakeen;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.Inegration.Elm;
using CREDIT.Integration.Core.Repositories.Base;
using CREDIT.Integration.Core.Repositories.Integration.Dakhlee;
using CREDIT.Integration.Core.Repositories.Integration.Elm;
using CREDIT.Integration.Core.Repositories.Integration.HyperPay;
using CREDIT.Integration.Core.Repositories.Integration.Lean;
using CREDIT.Integration.Core.Repositories.Integration.Nafath;
using CREDIT.Integration.Core.Repositories.Integration.Simah;
using CREDIT.Integration.Core.Repositories.Integration.Yakeen;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Infrastructure.Helpers;
using CREDIT.Integration.Infrastructure.Integration.BlackList;
using CREDIT.Integration.Infrastructure.Integration.Elm;
using CREDIT.Integration.Infrastructure.Integration.HyperPay;
using CREDIT.Integration.Infrastructure.Integration.Lean;
using CREDIT.Integration.Infrastructure.Integration.Nafath;
using CREDIT.Integration.Infrastructure.Integration.Provider_Integration.RiyadBank;
using CREDIT.Integration.Infrastructure.Integration.Simah;
using CREDIT.Integration.Infrastructure.Repositories.Base;
using CREDIT.Integration.Infrastructure.Repositories.Integration.Dakhlee;
using CREDIT.Integration.Infrastructure.Repositories.Integration.Elm;
using CREDIT.Integration.Infrastructure.Repositories.Integration.HyperPay;
using CREDIT.Integration.Infrastructure.Repositories.Integration.Lean;
using CREDIT.Integration.Infrastructure.Repositories.Integration.Nafath;
using CREDIT.Integration.Infrastructure.Repositories.Integration.Simah;
using CREDIT.Integration.Infrastructure.Repositories.Integration.Yakeen;
using CREDIT.Integration.Infrastructure.Service;
using CREDIT.Integration.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using Refit;

namespace CREDIT.Integration.Application.Integration
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddIntegrationDependencyInjection(this IServiceCollection services, AppSettingsConfiguration config)
        {
            services.AddMediatR(cf => cf.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

            services.AddSingleton(config);
            services.AddScoped<GlobalInfo>();

            services.AddDbContext<NAQDIIntegrationLogContext>(
                m => m.UseSqlServer(config.ConnectionStrings.NAQDILogDB));

            services.AddDbContext<NAQDIIntegrationContext>(
                m => m.UseSqlServer(config.ConnectionStrings.NAQDIDB));

            #region infra
            services.AddScoped(typeof(Core.Repositories.Base.IRepository<>), typeof(Repository<>));
            services.AddScoped(typeof(IRepositoryLog<>), typeof(RepositoryLog<>));


            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IUnitOfWorkLog, UnitOfWorkLog>();


            //services.AddScoped<IHttpClient, Infrastructure.Helpers.HttpClient>();

            AddRefitHttpClients(services, config);

            services.AddScoped<IUtilities, Utilities>();
            services.AddScoped<IYakeenTokenRepository, YakeenTokenRepository>();
            services.AddScoped<IBlackListServiceRequestRepository, BlackListServiceRequestRepository>();

            //services.AddScoped(typeof(IYakeenWebClient), typeof(YakeenWebClient));
            //if (config.YakeenSettings.EnableIntegeration)
            //{
                services.AddScoped(typeof(IYakeenWebClient), typeof(YakeenWebClient));
                //services.AddTransient<YakeenHeader>();
            //}
            //else
            //{
            //    services.AddScoped(typeof(IYakeenWebClient), typeof(YakeenWebClientDummy));
            //}

            services.AddScoped(typeof(ILeanWebClient), typeof(LeanWebClient));

            services.AddScoped(typeof(IDakhleeWebClient), typeof(DakhleeWebClient));

            services.AddScoped(typeof(IMobileVerificationWebClient), typeof(MobileVerificationWebClient));

            services.AddScoped(typeof(ISimahWebClient), typeof(SimahWebClient));

            services.AddScoped(typeof(INafathWebClient), typeof(NafathWebClient));

            services.AddScoped(typeof(IBlackListWebClient), typeof(BlackListWebClient));

            services.AddScoped(typeof(INafathRequestRepository), typeof(NafathRequestRepository));

            services.AddScoped<ICustomerInvoiceRepository, CustomerInvoiceRepository>();
            services.AddScoped<IYakeenAddressRepository, YakeenAddressRepository>();
            services.AddScoped<IYakeenClientRepository, YakeenClientRepository>();
            services.AddScoped<IDakhleeClientRepository, DakhleeClientRepository>();
            services.AddScoped<IMobileVerificationRepository, MobileVerificationRepository>();
            services.AddScoped<IYakeenTokenRepository, YakeenTokenRepository>();
            services.AddScoped<ISimahTokenRepository, SimahTokenRepository>();
            services.AddScoped<ISimahClientRepository, SimahClientRepository>();
            services.AddScoped<ILeanTokenRepository, LeanTokenRepository>();
            services.AddScoped<ILeanIbanVerificationRepository, LeanIbanVerificationRepository>();
            services.AddScoped<IDakhleeTokenRepository, DakhleeTokenRepository>();
            services.AddScoped<IMobileVerificationTokenRepository, MobileVerificationTokenRepository>();

            services.AddSingleton<InMemoryMessageQueue>();
            services.AddScoped<IIntegrationLogJob, IntegrationLogJob>();
            #endregion

            #region application services
            services.AddScoped<IYakeenService, YakeenService>();
            services.AddScoped<INafathService, NafathService>();
            services.AddScoped<IDakhleeService, DakhleeService>();
            services.AddScoped<IMobileVerificationService, MobileVerificationService>();
            services.AddScoped<ISimahService, SimahService>();
            services.AddScoped<ILeanService, LeanService>();

            services.AddScoped<ISMSProvider, SMSProvider>();
            services.AddTransient<IMailSender, MailSender>();
            services.AddTransient<IMailCreator, MailCreator>();

            services.AddScoped<IEmailNotificationService, EmailNotificationService>();

            services.AddTransient<IHyperPayWebClient, HyperPayWebClient>();

            services.AddScoped<IHyperPayService, HyperPayService>();
            #endregion



            return services;
        }

        private static void AddRefitHttpClients(IServiceCollection services, AppSettingsConfiguration config)
        {
            services.AddRefitClient<IYakeenHttp>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.YakeenSettings.BaseURL))
                .AddStandardResilienceHandler(ResilienceStrategy());
            services.AddRefitClient<IYakeenLoginHttp>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.YakeenSettings.LoginBaseURL))
                .AddStandardResilienceHandler(ResilienceStrategy());

            services.AddRefitClient<INafathHttp>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.NafathSettings.BaseUrl))
                .AddStandardResilienceHandler(ResilienceStrategy());

            services.AddRefitClient<IBlackListHttp>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.BlackListSettings.URL1))
                .AddStandardResilienceHandler(ResilienceStrategy());

            // Dakhli Services use BaseUrl (e.g., https://ivp-stg.api.elm.sa for staging)
            services.AddRefitClient<IDakhleeHttp>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.DakhleeSettings.BaseUrl ?? "https://ivp-stg.api.elm.sa"))
                .AddStandardResilienceHandler(ResilienceStrategy());

            // Auth Token uses TokenUrl (can be different from service URL)
            services.AddRefitClient<IElmAuthHttp>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.DakhleeSettings.TokenUrl))
                .AddStandardResilienceHandler(ResilienceStrategy());

            services.AddRefitClient<ISimahHttp>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.SimahSettings.BaseURL))
                .AddStandardResilienceHandler(ResilienceStrategy());

            services.AddRefitClient<ISmsHttp>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.SmsRepositoryConstants.StcSmsServiceUrl))
                .AddStandardResilienceHandler(ResilienceStrategy());

            services.AddRefitClient<IMobileVerificationAuthHttp>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.MobileVerificationSettings?.AuthorizationUrl ?? "https://ivp.api.elm.sa"))
                .AddStandardResilienceHandler(ResilienceStrategy());

            services.AddRefitClient<IMobileVerificationHttp>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.MobileVerificationSettings?.URL ?? "https://mobile-verification.api.elm.sa"))
                .AddStandardResilienceHandler(ResilienceStrategy());

            services.AddRefitClient<ILeanAuthHttp>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.LeanSettings.TokenURL))
                .AddStandardResilienceHandler(ResilienceStrategy());

            services.AddRefitClient<ILeanIbanHttp>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.LeanSettings.VerifyIbanURL))
                .AddStandardResilienceHandler(ResilienceStrategy());


            services.AddRefitClient<IHyperPayHttp>()
                //.ConfigureHttpClient(c => c.BaseAddress = new Uri("https://eu-test.oppwa.com"))
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.HyperPaySettings.BaseURL))
                //.ConfigureHttpClient(c => c.BaseAddress = new Uri("https://eu-prod.oppwa.com/"))
                .AddStandardResilienceHandler(ResilienceStrategy());
           
            services.AddRefitClient<IRiyadBankHttp>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.RiyadBankSettings.BaseURL))
                .AddStandardResilienceHandler(ResilienceStrategy());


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
