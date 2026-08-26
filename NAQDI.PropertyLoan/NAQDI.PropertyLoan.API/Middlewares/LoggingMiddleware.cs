using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using CREDIT.PropertyLoan.Application.Services;
using Serilog;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using System.Threading;
using CREDIT.PropertyLoan.Application;
using Microsoft.Extensions.DependencyInjection;
using CREDIT.Core.Enum;
using CREDIT.Integration.Core.Enum;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Infrastructure.Service.Log;
using MediatR;
using CREDIT.Core.Services;

namespace CREDIT.PropertyLoan.API.Middlewares
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceProvider _serviceProvider;

        public LoggingMiddleware(RequestDelegate next, IServiceProvider serviceProvider)
        {
            _next = next;
            _serviceProvider= serviceProvider;
        }

        public async Task Invoke(HttpContext context )
        {
            var dateBefore = DateTime.Now;
            try
            {
                await ExceptionLog.LogRequest(context);
                //var originalResponseBody = context.Response.Body;

                //using (var responseBody = new MemoryStream())
                //{
                //    context.Response.Body = responseBody;
                await _next.Invoke(context);
                var dateAfter = DateTime.Now;
                //SendDelayWarningEmail(dateBefore, dateAfter);
                //    await LogResponse(context, responseBody, originalResponseBody);
                //}
            }
            catch (Exception error)
            {
                Log.Error(error.ToString());

                //Get target controller info
                var controllerActionDescriptor = context?
                    .GetEndpoint()?
                    .Metadata
                    .GetMetadata<ControllerActionDescriptor>();

                //get controllerName & actionName
                var controllerName = controllerActionDescriptor?.ControllerName;
                var actionName = controllerActionDescriptor?.ActionName;

                //get QueryString
                var req = context?.Request;
                var queryString = req?.QueryString.Value?.ToString();

                // get request body 
                //string bodyStr;
                //bodyStr = await ExceptionLog.GetRequestBody(req);



                //**Get Log service and entity info by refliction

                //Get target log entity by the traget controller name
                //Type? entityType = Type.GetType("CREDIT.Core.Entities.Logs.Logging." + controllerName + "Log, CREDIT.Core");

                //var logServiceWithGenericType = typeof(LogService<>).MakeGenericType(entityType);

                //dynamic service = Activator.CreateInstance(logServiceWithGenericType, new object[] { unitOfWork });
                //dynamic logEnitity = Activator.CreateInstance(entityType, new object[] {
                //    actionName
                //    , queryString
                //    , bodyStr
                //    , DateTime.Now
                //    , ""
                //    ,GetLocalIpAddress()
                //    , GetServerIp(context)
                //    , GetUserExternalIp(context)
                //    , ""
                //    , ""
                //    , error?.Message
                //    , error?.ToString()
                //,""
                //, Constants.ProductTypeId}
                //);


                //finally call service.create to insert the log
                //await service.Create(logEnitity,  new CancellationToken());
                //****
                //var dateAfter = DateTime.Now;
                //using (var scope = _serviceProvider.CreateScope())
                //{

                //    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                //    var logEvent = new NqdiLogEvent();
                //    logEvent.Log = logEnitity;
                //    mediator.Publish(logEvent, new CancellationToken());
                //    ;

                //    //SendDelayWarningEmail(dateBefore, dateAfter);
                //}


                switch (error)
                {
                    case AppException e:
                        {
                            await ExceptionLog.LogAndReturnAppEcxeption(context, error, actionName, queryString, e);
                            return;
                        }
                    default:
                        {
                            await ExceptionLog.LogException(context, error, actionName, queryString);
                            return;
                        }
                }
            }
        }

        //private void SendDelayWarningEmail(DateTime dateBefore, DateTime dateAfter)
        //{
        //    using (var scope = _serviceProvider.CreateScope())
        //    {
        //        var setting = scope.ServiceProvider.GetRequiredService<AppSettingsConfiguration>();
        //        if (dateAfter.Subtract(dateBefore).TotalSeconds > setting.MailSettings.MaxRequestTime)
        //        {
        //            var input = CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create
        //                 (
        //                   Lang: "En",
        //                  UserId: "",
        //                  QuotationNo: "",
        //                  CreateionDate: DateTime.Now.ToString(),
        //                  Status: "",
        //                  Type: ProductTypeEnum.PersonalLoan.ToString(),
        //                  Provider: "",
        //                  Method: EN_MailMethodsEnum.Support,
        //                  To: setting.MailSettings.SupportEmail,
        //                  ClientId: "",
        //                  ProductTypeId: 1,
        //                  Token: "",
        //                  Message: $"request takes {dateAfter.Subtract(dateBefore).TotalMilliseconds}, which exceeds max request time {setting.MailSettings.MaxRequestTime} seconds"
        //                 );

        //            var emailService = scope.ServiceProvider.GetRequiredService<IEmailNotification>();
        //            emailService.SendMailAsync(input, new CancellationToken());
        //        }
        //    }
        //}

        //public static string GetServerIp(HttpContext context)
        //{
        //    try
        //    {
        //        IPAddress ipAddressString = context.Connection.LocalIpAddress;
        //        string remoteAddr = context.GetServerVariable("REMOTE_ADDR");
        //        string localAddr = context.GetServerVariable("LOCAL_ADDR");
        //        string serverAddr = context.GetServerVariable("SERVER_ADDR");
        //        string remoteHost = context.GetServerVariable("REMOTE_HOST");

        //        string result = "LocalIpAddress: " + ipAddressString.ToString();
        //        result += "  REMOTE_ADDR: " + remoteAddr + "  LOCAL_ADDR:" + localAddr
        //            + "  SERVER_ADDR:" + serverAddr + "  REMOTE_HOST:" + remoteHost;

        //        return result;
        //    }
        //    catch (Exception e)
        //    {
        //        return "";
        //    }
        //}
        //public static string GetLocalIpAddress()
        //{
        //    try
        //    {
        //        var host = Dns.GetHostEntry(Dns.GetHostName());
        //        foreach (var ip in host.AddressList)
        //        {

        //            if (ip.AddressFamily == AddressFamily.InterNetwork)
        //            {
        //                return ip.ToString();
        //            }
        //        }
        //        return "";
        //    }
        //    catch (Exception e)
        //    {
        //        return "";
        //    }
        //}

        //public static string GetUserExternalIp(HttpContext context)
        //{
        //    try
        //    {
        //        IPAddress remoteIpAddress = context.Connection.RemoteIpAddress;
        //        string result = "";
        //        if (remoteIpAddress != null)
        //        {
        //            // If we got an IPV6 address, then we need to ask the network for the IPV4 address 
        //            // This usually only happens when the browser is on the same machine as the server.
        //            if (remoteIpAddress.AddressFamily == AddressFamily.InterNetworkV6)
        //            {
        //                remoteIpAddress = Dns.GetHostEntry(remoteIpAddress).AddressList
        //                    .First(x => x.AddressFamily == AddressFamily.InterNetwork);
        //            }
        //            result = remoteIpAddress.ToString();
        //        }
        //        return result;
        //    }
        //    catch (Exception e)
        //    {
        //        return "";
        //    }
        //}

        //private async Task LogResponse(HttpContext context, MemoryStream responseBody, Stream originalResponseBody)
        //{
        //    var responseContent = new StringBuilder();
        //    responseContent.AppendLine("=== Response Info ===");

        //    responseContent.AppendLine("-- headers");
        //    foreach (var (headerKey, headerValue) in context.Response.Headers)
        //    {
        //        responseContent.AppendLine($"header = {headerKey}    value = {headerValue}");
        //    }

        //    responseContent.AppendLine("-- body");
        //    responseBody.Position = 0;
        //    var content = await new StreamReader(responseBody).ReadToEndAsync();
        //    responseContent.AppendLine($"body = {content}");
        //    responseBody.Position = 0;
        //    await responseBody.CopyToAsync(originalResponseBody);
        //    context.Response.Body = originalResponseBody;

        //    Log.Information(responseContent.ToString());
        //}

        //private async Task LogRequest(HttpContext context)
        //{
        //    var requestContent = new StringBuilder();
        //    var controllerActionDescriptor = context?.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();
        //    var controllerName = controllerActionDescriptor?.ControllerName;
        //    var actionName = controllerActionDescriptor?.ActionName;

        //    requestContent.AppendLine($"event_type = {controllerName}, event_name = {actionName}");
        //    requestContent.AppendLine($"method = {context.Request.Method.ToUpper()}");
        //    requestContent.AppendLine($"path = {context.Request.Path}");

        //    requestContent.AppendLine("-- headers");
        //    foreach (var (headerKey, headerValue) in context.Request.Headers)
        //    {
        //        requestContent.AppendLine($"header = {headerKey}    value = {headerValue}");
        //    }

        //    requestContent.AppendLine("-- body");
        //    context.Request.EnableBuffering();
        //    var requestReader = new StreamReader(context.Request.Body);
        //    var content = await requestReader.ReadToEndAsync();
        //    requestContent.AppendLine($"body = {content}");

        //    Log.Information(requestContent.ToString());
        //    context.Request.Body.Position = 0;
        //}

    }
}
