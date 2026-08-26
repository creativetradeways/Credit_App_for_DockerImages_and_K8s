using System;
using Credit.Admin.Application.Services.Interfaces;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.Repositories.Ticket;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Infrastructure.Repositories.Ticket;
using CREDIT.Auth.Infrastructure.UnitOfWork;
using CREDIT.Core;
using CREDIT.Core.Global;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Application.Services.Yakeen;
using CREDIT.Integration.Core.Repositories.Integration.Yakeen;
using CREDIT.Integration.Infrastructure.Repositories.Integration.Yakeen;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using NQDI.Admin.Application.Services;
using NQDI.Admin.Application.Services.Interfaces;
using Polly;
using Refit;
using IEmailNotificationService = NQDI.Admin.Application.Services.Interfaces.IEmailNotificationService;

namespace NQDI.Admin.Application
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddAdminApplicationDependencyInjection(this IServiceCollection services, AppSettingsConfiguration config)
		{
            services.AddMediatR(cf => cf.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
            services.AddSingleton(config);
            services.AddScoped<IProviderService, ProviderService>();
            services.AddScoped<GlobalInfo>();
            services.AddScoped<IEmailNotificationService, EmailNotificationService>();
            services.AddScoped<ISmsNotificationService, SmsNotificationService>();
            services.AddScoped<IInvoiceService, InvoiceService>();
            services.AddScoped<ICustomerInvoice, CustomerInvoiceService>();
            services.AddScoped<IProviderCommissionService, ProviderCommissionService>();
            services.AddScoped<IUserDataService, UserDataService>();
            services.AddScoped<IFinanceService, FinanceService>();
            services.AddScoped<ICustomerFees, CustomerFeesService>();


            services.AddScoped<IComplaintsService,ComplaintsService>();

            //services.AddScoped<IUserService, UserService>();
            //services.AddScoped<IRoleService, RoleService>();
            //services.AddScoped<IAuthenticateService, AuthenticateService>();
            //services.AddScoped<INotificationService, NotificationService>();
            //services.AddScoped(typeof(IService<,,>), typeof(BaseService<,,>));
            //services.AddScoped(typeof(ILogService<>), typeof(LogService<>));
            //services.AddScoped(typeof(IFileService), typeof(FileService));
            //services.AddSingleton(typeof(AppSettingsConfiguration));
            services.AddScoped<ITicketService, TicketService>();
            //services.AddScoped<IBlackListService, BlackListService>();
            //services.AddScoped<IMemberService, MemberService>();
            //services.AddScoped<IFinanceService, FinanceService>();
            //services.AddScoped<IServiceProviderLogService, ServiceProviderLogService>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IUnitOfWorkLog, UnitOfWorkLog>();
            //services.AddScoped<INQDIUnitOfWorkLog, NQDIUnitOfWorkLog>();
            //services.AddScoped<IYakeenClientRepository, YakeenClientRepository>();
            //services.AddScoped<IFinanceProviderLog, FinanceProviderLog>();
            //services.AddScoped<IFinanceReportService, FinanceReportService>();
            //services.AddScoped<IErrorLog, ErrorLog>();
            //services.AddScoped<ISocialStatusRepository, SocialStatusRepository>();
            //services.AddScoped<IInvoiceService, InvoiceService>();
            //services.AddScoped< IUserTicketRepository, UserTicketRepository>();
            //services.AddScoped< IUserTicketRepository, UserTicketsRepository>();

            services.AddTransient<IntegrationHeaderHandler>();

            services.AddRefitClient<IAuthEmailNotification>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.SystemUrl.SendEmail))
                .AddHttpMessageHandler<IntegrationHeaderHandler>()
                .AddStandardResilienceHandler(ResilienceStrategy());

            services.AddRefitClient<IAuthSmsNotification>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(config.SystemUrl.SendSms))
                .AddHttpMessageHandler<IntegrationHeaderHandler>()
                .AddStandardResilienceHandler(ResilienceStrategy());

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
