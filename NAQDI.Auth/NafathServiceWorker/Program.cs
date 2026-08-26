using Microsoft.AspNetCore.Builder;
using NafathServiceWorker;
using NAQDI.Auth.Application;
using NAQDI.Auth.Core;
using NAQDI.Auth.Core.Global;
using NAQDI.Auth.Infrastructure;
using NAQDI.Auth.Infrastructure.Data;
using NAQDI.Auth.Infrastructure.Notifications;
using Microsoft.Extensions.Logging.Configuration;
using Microsoft.Extensions.Logging.EventLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NAQDI.Auth.Application.Mapper;
using NAQDI.Auth.Application.Services.Integration;
using NAQDI.Auth.Application.Services.UseCases;
using NAQDI.Auth.Application.Services;
using NAQDI.Auth.Core.Services.Integration;
using NAQDI.Auth.Infrastructure.UnitOfWork;
using NAQDI.Auth.Core.UnitOfWork;
using NAQDI.Auth.Core.Repositories.Integration.Nafath;
using NAQDI.Auth.Core.Repositories.Integration.Notification;
using NAQDI.Auth.Infrastructure.Repositories.Integration.Notification;
using NAQDI.Auth.Infrastructure.Repositories.Integration.Nafath;
using NAQDI.Auth.Core.Notifications;
using NAQDI.Auth.Core.Helpers;
using NAQDI.Auth.Core.Inegration.SMS;
using NAQDI.Auth.Infrastructure.SMS;
using NAQDI.Auth.Infrastructure.Helpers;
using NAQDI.Auth.Infrastructure.Integration.Nafath;
using NAQDI.Auth.Core.Inegration.Nafath;
using HttpClient = NAQDI.Auth.Infrastructure.Helpers.HttpClient;
using Microsoft.EntityFrameworkCore;
using NAQDI.Auth.Core.Repositories.Integration.Dakhlee;
using NAQDI.Auth.Core.Repositories.Integration.Elm;
using NAQDI.Auth.Core.Repositories.Integration.Simah;
using NAQDI.Auth.Core.Repositories.Integration.Yakeen;
using NAQDI.Auth.Core.Repositories.Ticket;
using NAQDI.Auth.Core.Repositories.User;
using NAQDI.Auth.Infrastructure.Repositories.Integration.Dakhlee;
using NAQDI.Auth.Infrastructure.Repositories.Integration.Elm;
using NAQDI.Auth.Infrastructure.Repositories.Integration.Simah;
using NAQDI.Auth.Infrastructure.Repositories.Integration.Yakeen;
using NAQDI.Auth.Infrastructure.Repositories.Ticket;
using NAQDI.Auth.Infrastructure.Repositories.User;
using NAQDI.Auth.Core.Repositories.Base;
using NAQDI.Auth.Infrastructure.Repositories.Base;
using NAQDI.Auth.Core.Repositories.Integration.SMS;
using NAQDI.Auth.Infrastructure.Repositories.Integration.SMS;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);
var config = new AppSettingsConfiguration();
IHost host = Host.CreateDefaultBuilder(args)
     .ConfigureAppConfiguration((hostContext, configBuilder) =>
     {
         configBuilder
             .SetBasePath(Directory.GetCurrentDirectory())
             .AddJsonFile("appsettings.json")
             .AddJsonFile($"appsettings.{hostContext.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: true)
             .Build();

         builder.Configuration.Bind(config);
     })

    .UseWindowsService(options =>
    {
        options.ServiceName = "Nafath Service";
    })
    .ConfigureServices(services =>
    {

        services.AddSingleton<AppSettingsConfiguration>(); 
 
        //builder.Services.Configure<AppSettingsConfiguration>(options =>builder.Configuration.Bind(config));


        File.WriteAllText("C:/serviceLog/config_NafathService.txt", JsonConvert.SerializeObject(config));


        services.AddDbContext<NAQDIAuthLogContext>(

               m => m.UseSqlServer(config.ConnectionStrings.NAQDIAuthLogDB), ServiceLifetime.Singleton);

        services.AddDbContext<NAQDIAuthContext>(

            m => m.UseSqlServer(config.ConnectionStrings.NAQDIAuthDB), ServiceLifetime.Singleton);

        services.AddSingleton<GlobalInfo>();
        services.AddHostedService<Worker>();

        services.AddSingleton(typeof(IRepository<>), typeof(Repository<>));
        services.AddSingleton(typeof(IRepositoryLog<>), typeof(RepositoryLog<>));
        services.AddSingleton<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<IUnitOfWorkLog, UnitOfWorkLog>();
        services.AddSingleton(typeof(INafathRequestRepository), typeof(NafathRequestRepository));
        services.AddSingleton<INotificationRepository, NotificationRepository>();
        services.AddSingleton<IUserSessionRepository, UserSessionRepository>();
        services.AddSingleton<IUserOTPRepository, UserOTPRepository>();
        services.AddSingleton<IUserPasswordRepository, UserPasswordRepository>();
        services.AddSingleton(typeof(INafathRequestRepository), typeof(NafathRequestRepository));
        services.AddSingleton<IYakeenAddressRepository, YakeenAddressRepository>();
        services.AddSingleton<IYakeenClientRepository, YakeenClientRepository>();
        services.AddSingleton<IDakhleeClientRepository, DakhleeClientRepository>();
        services.AddSingleton<IMobileVerificationRepository, MobileVerificationRepository>();
        services.AddSingleton<IYakeenTokenRepository, YakeenTokenRepository>();
        services.AddSingleton<IUserTicketRepository, UserTicketRepository>();
        services.AddSingleton<ISimahTokenRepository, SimahTokenRepository>();
        services.AddSingleton<ISimahClientRepository, SimahClientRepository>();
        services.AddSingleton<ISmsProviderSettingsRepository, SmsProviderSettingsRepository>();


        services.AddSingleton<INotificationContext, NotificationContext>();
        services.AddSingleton<IHttpClient, HttpClient>();

        services.AddSingleton<IUtilities, Utilities>();


        services.AddSingleton<INafathWebClient, NafathWebClient>();
        services.AddSingleton<IBlackListWebClient, BlackListWebClient>();


        services.AddSingleton(typeof(IService<,,>), typeof(BaseService<,,>));
        services.AddSingleton(typeof(ILogService<>), typeof(LogService<>));
        services.AddSingleton<INafathService, NafathService>();
        services.AddSingleton<INotificationService, NotificationService>();


        var configMapper = new AutoMapper.MapperConfiguration(cfg =>
        {
            cfg.AddProfile(new MappingProfile());
        });
        var mapper = configMapper.CreateMapper();
        services.AddSingleton(mapper);

        services.AddSignalR();






    })
    .Build();

await host.RunAsync();
