using System;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers; 
using CREDIT.Auth.Core.Repositories.Base;
using CREDIT.Auth.Core.Repositories.Complain;
using CREDIT.Auth.Core.Repositories.Departments;
using CREDIT.Auth.Core.Repositories.Notification;
using CREDIT.Auth.Core.Repositories.SMS;
using CREDIT.Auth.Core.Repositories.Ticket;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Data;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Infrastructure.Notification;
using CREDIT.Auth.Infrastructure.Repositories.Base;
using CREDIT.Auth.Infrastructure.Repositories.Complain;
using CREDIT.Auth.Infrastructure.Repositories.Department;
using CREDIT.Auth.Infrastructure.Repositories.Integration.Notification;
using CREDIT.Auth.Infrastructure.Repositories.Integration.SMS;
using CREDIT.Auth.Infrastructure.Repositories.Ticket;
using CREDIT.Auth.Infrastructure.Repositories.User; 
using CREDIT.Auth.Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using Refit;
using StackExchange.Redis;
//using static Org.BouncyCastle.Math.EC.ECCurve;

namespace CREDIT.Auth.Infrastructure
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddAuthContextDependencyInjection(this IServiceCollection services, AuthAppSettingsConfiguration settings)
        {
            //configure LogERP DB
            services.AddDbContext<NAQDIAuthLogContext>(
                 m => m.UseSqlServer(settings.ConnectionStrings.NAQDIAuthLogDB));

            // For ERP Identity
            services.AddDbContext<NAQDIAuthContext>(
                m => m.UseSqlServer(settings.ConnectionStrings.NAQDIAuthDB));

            return services;

        }

        public static IServiceCollection AddAuthContextDependencyInjectionSingleTon(this IServiceCollection services, AuthAppSettingsConfiguration settings)
        {
            //configure LogERP DB
            services.AddDbContext<NAQDIAuthLogContext>(
                 m => m.UseSqlServer(settings.ConnectionStrings.NAQDIAuthLogDB), ServiceLifetime.Singleton);

            // For ERP Identity
            services.AddDbContext<NAQDIAuthContext>(
                m => m.UseSqlServer(settings.ConnectionStrings.NAQDIAuthDB), ServiceLifetime.Singleton);

            return services;

        }
        public static IServiceCollection AddAuthInfrastructureDependencyInjection(this IServiceCollection services, AuthAppSettingsConfiguration settings)
        {

            //services.AddScoped<IGlobalInfo, GlobalInfo>();
            services.AddScoped<GlobalInfo>();
            services.AddScoped<CREDIT.Core.Global.GlobalInfo>();

            services.AddSingleton(settings);
            //services.AddSingleton<IAppSettingsConfiguration, AppSettingsConfiguration>();
            services.AddSingleton<AuthAppSettingsConfiguration>();
            
            services.AddIdentity<ApplicationUser<string>, ApplicationRole<string>>()
                .AddEntityFrameworkStores<NAQDIAuthContext>()
                .AddDefaultTokenProviders();

            services.Configure<IdentityOptions>(opt =>
            {
                opt.Lockout.AllowedForNewUsers = true;
                opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(2);
                opt.Lockout.MaxFailedAccessAttempts = 3;
                
            });

            // Overwrite the default password complixity
            services.Configure<IdentityOptions>(option =>
            {
                option.Password.RequiredLength = 8;  
                option.Password.RequireUppercase = true;
                option.Password.RequireLowercase = true;
                option.Password.RequireDigit = true;
                option.Password.RequireNonAlphanumeric = true;
                option.User.RequireUniqueEmail = true;
            }
            );

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped(typeof(IRepositoryLog<>), typeof(RepositoryLog<>));
            services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
            services.AddScoped<IUnitOfWorkLog, UnitOfWorkLog>();
            
            services.AddScoped<UserManager<ApplicationUser<string>>>();
            services.AddScoped<ApplicationSignInManager>();
            services.AddScoped<IApplicationUserManager, ApplicationUserManager>();
            services.AddScoped<ApplicationUserManager>();
            services.AddScoped<IProviderUserManager, ProviderUserManager>();
            services.AddScoped<ProviderUserManager>();
            services.AddScoped<ICreditAdminUserManager, CreditAdminUserManager>();
            services.AddScoped<CreditAdminUserManager>();
            

            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<IFinanceUserRepository, FinanceUserRepository>();
            services.AddScoped<INotificationContext, NotificationContext>();
            services.AddScoped<IHttpClient, HttpClient>();

            services.AddTransient<IntegrationHeaderHandler>();
            
            services.AddRefitClient<IAuthEmailNotification>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(settings.SystemUrl.SendEmail))
                .AddHttpMessageHandler<IntegrationHeaderHandler>()
                .AddStandardResilienceHandler(ResilienceStrategy());

            services.AddRefitClient<IAuthSmsNotification>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(settings.SystemUrl.SendSms))
                .AddHttpMessageHandler<IntegrationHeaderHandler>()
                .AddStandardResilienceHandler(ResilienceStrategy());

            services.AddScoped<ISmsProviderSettingsRepository, SmsProviderSettingsRepository>();
            services.AddScoped<IAuthUtilities, AuthUtilities>();
            services.AddScoped<ITokenHondler, TokenHondler>();

            //services.AddScoped(typeof(ICacheHandler<>), typeof(CacheHandler<>));
            //services.AddStackExchangeRedisCache(options =>
            //{
            //    options.Configuration = settings.RedisSettings.ConnectionString; 
            //});
            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var options = ConfigurationOptions.Parse(settings.RedisSettings.ConnectionString);
                options.AbortOnConnectFail = true; // throw an exception on startup if Redis is unavailable
                return ConnectionMultiplexer.Connect(options);
            });
            services.AddScoped(typeof(CREDIT.Auth.Core.Helpers.IRedisCacheService<>), typeof(RedisCacheService<>));


            services.AddScoped(typeof(IPasswordHasher<>), typeof(PasswordHasher<>));
            //services.AddScoped(typeof(IYakeenWebClient), typeof(YakeenWebClient));
            services.AddScoped<IUserSessionRepository, UserSessionRepository>();
            services.AddScoped<IUserOTPRepository, UserOTPRepository>();
            services.AddScoped<IUserPasswordRepository, UserPasswordRepository>();
            services.AddScoped<IUserTicketRepository, UserTicketRepository>();
            services.AddScoped<IUserTicketCommentRepository, UserTicketCommentRepository>();
            services.AddScoped<IComplainCommentRepository, ComplainCommentRepository>();
            services.AddScoped<IDepartmentRepository, DepartmentRepository>();

            services.AddScoped<ISessionManager, SessionManager>();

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
