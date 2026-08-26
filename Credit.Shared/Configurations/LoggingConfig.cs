using Microsoft.Extensions.Configuration;
using Serilog.Events;
using Serilog.Formatting.Elasticsearch;
using Serilog.Sinks.Elasticsearch;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Serilog.Exceptions;
using Microsoft.AspNetCore.Http;
using Serilog.Context;

namespace Credit.Shared.Configurations
{
    public class LoggingConfig
    {
        public static void ConfigureSerilogLogging(
            string environment,
            IConfigurationRoot configuration,
            string elasticSearchUrl,
            string assemblyName)
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
                .Enrich.FromLogContext()
                .Enrich.WithExceptionDetails()
                .Enrich.WithEnvironmentName()
                .Enrich.WithMachineName()
                .Enrich.WithClientIp()
                .Enrich.WithCorrelationId()
                .Enrich.FromLogContext()
                .Enrich.WithRequestHeader("User-Agent")
                .WriteTo.Console()
                .WriteTo.Debug()
                .WriteTo.File("logs/actions.txt", rollingInterval: RollingInterval.Day, outputTemplate:
                @"{Timestamp:HH:mm:ss} CLient IP: {ClientIp} Correlation Id: {CorrelationId}
                  UserName: {UserName} UserId: {UserId} SessionId: {SessionId} User Agent: {UserAgent}
                  {Message} {NewLine}
                  {Exception}{NewLine}", restrictedToMinimumLevel: LogEventLevel.Information)
                .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(elasticSearchUrl))
                {
                    AutoRegisterTemplate = true,
                    AutoRegisterTemplateVersion = AutoRegisterTemplateVersion.ESv6,
                    IndexFormat = $"{assemblyName!.ToLower().Replace(".", "-")}-{environment?.ToLower().Replace(".", "-")}-{DateTime.UtcNow:yyyy-MM}",
                    NumberOfReplicas = 1,
                    NumberOfShards = 2,
                    CustomFormatter = new ElasticsearchJsonFormatter()

                })
                .Destructure.ToMaximumDepth(5)
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            Log.Information("App start");

        }

        public static void ConfigureSerilogLoggingOnlyFile(
            string environment,
            IConfigurationRoot configuration,            
            string assemblyName)
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
                .Enrich.FromLogContext()
                .Enrich.WithExceptionDetails()
                .Enrich.WithEnvironmentName()
                .Enrich.WithMachineName()
                .Enrich.WithClientIp()
                .Enrich.WithCorrelationId()
                .Enrich.FromLogContext()
                .Enrich.WithRequestHeader("User-Agent")
                .WriteTo.Console()
                .WriteTo.Debug()
                .WriteTo.File("logs/actions.txt", rollingInterval: RollingInterval.Day, outputTemplate:
                @"{Timestamp:HH:mm:ss} CLient IP: {ClientIp} Correlation Id: {CorrelationId}
                  UserName: {UserName} UserId: {UserId} SessionId: {SessionId} User Agent: {UserAgent}
                  {Message} {NewLine}
                  {Exception}{NewLine}", restrictedToMinimumLevel: LogEventLevel.Information)                
                .Destructure.ToMaximumDepth(5)
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            Log.Information("App start");

        }
        public static void LogUserData(HttpContext context)
        {
            LogContext.PushProperty("UserName", context.User.Identities.FirstOrDefault().FindFirst("UserName")?.Value.Substring(0, 4) + "-*");
            LogContext.PushProperty("UserId", context.User.Identities.FirstOrDefault().FindFirst("userId")?.Value.Substring(0, 8) + "-*");
            LogContext.PushProperty("SessionId", context.User.FindFirst("SessionId")?.Value);
        }
    }
}
