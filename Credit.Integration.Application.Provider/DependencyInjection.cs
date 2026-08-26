using Credit.Integration.Application.Providers.Services.Interfaces;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Integeration.Application.Providers.Funding;
using CREDIT.Integeration.Application.Providers.Funding.Providers;
using CREDIT.Integeration.Application.Providers.Services.Interfaces;
using CREDIT.Integeration.Application.Providers.Services.RiyadBank;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.Inegration.Elm;
using CREDIT.Integration.Core.Inegration.ProvidersIntegration.RiyadBank;
using CREDIT.Integration.Core.Repositories.Base;
using CREDIT.Integration.Core.Repositories.Integration.Dakhlee;
using CREDIT.Integration.Core.Repositories.Integration.Elm;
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

namespace CREDIT.Integeration.Application.Providers
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddProviderIntegrationDependencyInjection(this IServiceCollection services, AppSettingsConfiguration config)
        {
            services.AddMediatR(cf => cf.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

            services.AddSingleton(config);
            services.AddScoped<GlobalInfo>();

            services.AddDbContext<NAQDIIntegrationLogContext>(
                m => m.UseSqlServer(config.ConnectionStrings.NAQDILogDB));

            services.AddDbContext<NAQDIIntegrationContext>(
                m => m.UseSqlServer(config.ConnectionStrings.NAQDIDB));

            #region infra
            //services.AddScoped(typeof(Core.Repositories.Base.IRepository<>), typeof(Repository<>));
            //services.AddScoped(typeof(IRepositoryLog<>), typeof(RepositoryLog<>));
            //services.AddScoped<IFundingProviderFactory, FundingProviderFactory>();
            //services.AddScoped<IFundingProviderLogFactory, FundingProviderLogFactory>();

            //services.AddScoped<IUnitOfWork, UnitOfWork>();

            //services.AddScoped<IUnitOfWorkLog, UnitOfWorkLog>();


            AddRefitHttpClients(services, config);

            //services.AddScoped<IUtilities, Utilities>();
            //services.AddScoped<IYakeenTokenRepository, YakeenTokenRepository>();
            //services.AddScoped<IBlackListServiceRequestRepository, BlackListServiceRequestRepository>();

            //services.AddScoped(typeof(IYakeenWebClient), typeof(YakeenWebClient));
             

            //services.AddScoped(typeof(ILeanWebClient), typeof(LeanWebClient));

            //services.AddScoped(typeof(IDakhleeWebClient), typeof(DakhleeWebClient));

            //services.AddScoped(typeof(IMobileVerificationWebClient), typeof(MobileVerificationWebClient));

            //services.AddScoped(typeof(ISimahWebClient), typeof(SimahWebClient));

            //services.AddScoped(typeof(INafathWebClient), typeof(NafathWebClient));

            //services.AddScoped(typeof(IBlackListWebClient), typeof(BlackListWebClient));

            //services.AddScoped(typeof(INafathRequestRepository), typeof(NafathRequestRepository));

            //services.AddScoped<IYakeenAddressRepository, YakeenAddressRepository>();
            //services.AddScoped<IYakeenClientRepository, YakeenClientRepository>();
            //services.AddScoped<IDakhleeClientRepository, DakhleeClientRepository>();
            //services.AddScoped<IMobileVerificationRepository, MobileVerificationRepository>();
            //services.AddScoped<IYakeenTokenRepository, YakeenTokenRepository>();
            //services.AddScoped<ISimahTokenRepository, SimahTokenRepository>();
            //services.AddScoped<ISimahClientRepository, SimahClientRepository>();
            //services.AddScoped<ILeanTokenRepository, LeanTokenRepository>();
            //services.AddScoped<ILeanIbanVerificationRepository, LeanIbanVerificationRepository>();

            //services.AddSingleton<InMemoryMessageQueue>();
            //services.AddScoped<IIntegrationLogJob, IntegrationLogJob>();
            //#endregion

            //#region application services
           

            services.AddTransient<IRiyadBankWebClient, RiyadBankWebClient>();
            services.AddTransient<IRiyadBankTokenWebClient, RiyadBankTokenWebClient>();

            services.AddScoped<IRiyadBankService, RiyadBankService>();
            services.AddScoped<IRiyadBankTokenService, RiyadBankTokenService>();
            #endregion


            return services;
        }

        private static void AddRefitHttpClients(IServiceCollection services, AppSettingsConfiguration config)
        {
            services.AddRefitClient<IRiyadBankTokenHttp>()
             .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.RiyadBankSettings.TokenBaseURL))
             .AddStandardResilienceHandler(ResilienceStrategy());

            services.AddRefitClient<IRiyadBankHttp>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.RiyadBankSettings.BaseURL))//.AddHttpMessageHandler<AuthHeaderHandler>()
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
