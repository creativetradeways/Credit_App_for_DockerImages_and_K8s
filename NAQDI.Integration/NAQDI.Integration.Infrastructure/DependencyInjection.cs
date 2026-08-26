//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.DependencyInjection;
//using CREDIT.Integration.Core;
//using CREDIT.Integration.Core.Global;
//using CREDIT.Integration.Core.Helpers;
//using CREDIT.Integration.Core.Inegration.Elm;
//using CREDIT.Integration.Core.Inegration.Simah;
//using CREDIT.Integration.Core.Inegration.Nafath;
//using CREDIT.Integration.Core.Repositories.Base;
//using CREDIT.Integration.Core.Repositories.Integration.Dakhlee;
//using CREDIT.Integration.Core.Repositories.Integration.Elm;
//using CREDIT.Integration.Core.Repositories.Integration.Nafath;
//using CREDIT.Integration.Core.Repositories.Integration.Simah;
//using CREDIT.Integration.Core.Repositories.Integration.Yakeen;
//using CREDIT.Integration.Core.UnitOfWork;
//using CREDIT.Integration.Infrastructure.Data;
//using CREDIT.Integration.Infrastructure.Helpers;
//using CREDIT.Integration.Infrastructure.Integration;
//using CREDIT.Integration.Infrastructure.Integration.Elm;
//using CREDIT.Integration.Infrastructure.Repositories.Base;
//using CREDIT.Integration.Infrastructure.Repositories.Integration.Dakhlee;
//using CREDIT.Integration.Infrastructure.Repositories.Integration.Elm;
//using CREDIT.Integration.Infrastructure.Repositories.Integration.Nafath;
//using CREDIT.Integration.Infrastructure.Repositories.Integration.Simah;
//using CREDIT.Integration.Infrastructure.Repositories.Integration.Yakeen;
//using CREDIT.Integration.Infrastructure.UnitOfWork;
//using System;
//using CREDIT.Integration.Infrastructure.Integration.Simah;
//using CREDIT.Integration.Infrastructure.Integration.Nafath;
//using CREDIT.Integration.Infrastructure.Service.Log;

//namespace CREDIT.Integration.Infrastructure
//{
//    public static class DependencyInjection
//    {

//        public static IServiceCollection AddIntegrationContextDependencyInjection(this IServiceCollection services, AppSettingsConfiguration settings)
//        {
//            //configure LogERP DB
//            services.AddDbContext<NAQDIIntegrationLogContext>(
//                 m => m.UseSqlServer(settings.ConnectionStrings.NAQDILogDB));

//            // For ERP Identity
//            services.AddDbContext<NAQDIIntegrationContext>(
//                m => m.UseSqlServer(settings.ConnectionStrings.NAQDIDB));

//            services.AddScoped<GlobalInfo>();

//            return services;

//        }

//        public static IServiceCollection AddIntegrationContextDependencyInjectionSingleTon(this IServiceCollection services, AppSettingsConfiguration settings)
//        {
//            //configure LogERP DB
//            services.AddDbContext<NAQDIIntegrationLogContext>(
//                 m => m.UseSqlServer(settings.ConnectionStrings.NAQDILogDB), ServiceLifetime.Singleton);

//            // For ERP Identity
//            services.AddDbContext<NAQDIIntegrationContext>(
//                m => m.UseSqlServer(settings.ConnectionStrings.NAQDIDB), ServiceLifetime.Singleton);

//            services.AddSingleton<GlobalInfo>();
//            return services;

//        }
//        public static IServiceCollection AddIntegrationInfrastructureDependencyInjection(this IServiceCollection services, AppSettingsConfiguration settings)
//        {


//            //services.AddIdentity<ApplicationUser<string>, ApplicationRole<string>>()
//            //    .AddEntityFrameworkStores<NAQDIAuthContext>()
//            //    .AddDefaultTokenProviders();

//            //services.Configure<IdentityOptions>(opt =>
//            //{
//            //    opt.Lockout.AllowedForNewUsers = true;
//            //    opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(2);
//            //    opt.Lockout.MaxFailedAccessAttempts = 3;
                
//            //});

//            // Overwrite the default password complixity
//            //services.Configure<IdentityOptions>(option =>
//            //{
//            //    option.Password.RequiredLength = 8;  
//            //    option.Password.RequireUppercase = true;
//            //    option.Password.RequireLowercase = true;
//            //    option.Password.RequireDigit = true;
//            //    option.Password.RequireNonAlphanumeric = true;
//            //    option.User.RequireUniqueEmail = true;
//            //}
//            //);

//            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
//            services.AddScoped(typeof(IRepositoryLog<>), typeof(RepositoryLog<>));


//            services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
//            services.AddScoped<IUnitOfWorkLog, UnitOfWorkLog>();

//            //services.AddScoped<IHttpClient, Helpers.HttpClient>();
//            //services.AddRefitClient<>()
//            //    .ConfigureHttpClient(c => c.BaseAddress = new Uri(settings.SayarahSettings.BaseUrl)));

//            services.AddScoped<IUtilities, Utilities>();
//            services.AddScoped<IYakeenTokenRepository, YakeenTokenRepository>();
//            services.AddScoped<IBlackListServiceRequestRepository, BlackListServiceRequestRepository>();
            
//            //services.AddStackExchangeRedisCache(options =>
//            //{
//            //    options.Configuration = settings.RedisSettings.ConnectionString; 
//            //});

//            //services.AddScoped(typeof(IYakeenWebClient), typeof(YakeenWebClient));
//            if (settings.YakeenSettings.EnableIntegeration)
//            {
//                services.AddScoped(typeof(IYakeenWebClient), typeof(YakeenWebClient));
//                //services.AddTransient<YakeenHeader>();
//            }
//            else
//            {
//                services.AddScoped(typeof(IYakeenWebClient), typeof(YakeenWebClientDummy));
//            }
//            services.AddScoped(typeof(IDakhleeWebClient), typeof(DakhleeWebClient));

//            services.AddScoped(typeof(IMobileVerificationWebClient), typeof(MobileVerificationWebClient));
//            services.AddScoped(typeof(ISimahWebClient), typeof(SimahWebClient));

//            services.AddScoped(typeof(INafathWebClient), typeof(NafathWebClient));

//            services.AddScoped(typeof(IBlackListWebClient), typeof(BlackListWebClient));

//            services.AddScoped(typeof(INafathRequestRepository), typeof(NafathRequestRepository));

//            services.AddScoped<IYakeenAddressRepository, YakeenAddressRepository>();
//            services.AddScoped<IYakeenClientRepository, YakeenClientRepository>();
//            services.AddScoped<IDakhleeClientRepository, DakhleeClientRepository>();
//            services.AddScoped<IMobileVerificationRepository, MobileVerificationRepository>();
//            services.AddScoped<IYakeenTokenRepository, YakeenTokenRepository>();
//            services.AddScoped<ISimahTokenRepository, SimahTokenRepository>();
//            services.AddScoped<ISimahClientRepository, SimahClientRepository>();

//            services.AddSingleton<InMemoryMessageQueue>();
//            services.AddHostedService<IntegrationLogJob>();

//            return services;
//        }
         
    
//    }
//}
