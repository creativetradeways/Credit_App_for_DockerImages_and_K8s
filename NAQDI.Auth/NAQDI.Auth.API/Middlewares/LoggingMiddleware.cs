using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.DependencyInjection;
using CREDIT.Auth.Application.Services;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Service.Log;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Integration.Core.Enum;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Utilities;
using Serilog;
using CREDIT.Auth.Core.Enum;
using Azure;


namespace CREDIT.Auth.API.Middlewares
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceProvider _serviceProvider;

        public LoggingMiddleware(RequestDelegate next, IServiceProvider serviceProvider)
        {
            _next = next;
            _serviceProvider = serviceProvider;
        }

        public async Task Invoke(HttpContext context, IUnitOfWorkLog unitOfWork)
        {
            var originalBodyStream = context.Response.Body;
            await LogRequest(context);

            await using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            var dateBefore = DateTime.Now;

            try
            {                
                await _next.Invoke(context);
                await LogResponse(context, responseBody, originalBodyStream);
                //var dateAfter = DateTime.Now;
                //SendDelayWarningEmail(dateBefore, dateAfter);

            }
            catch (Exception error)
            {
                context.Response.Body = originalBodyStream;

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
                var QueryString = req?.QueryString.Value?.ToString();

                // get request body 
                //string bodyStr;
                //req.EnableBuffering();
                //req.Body.Seek(0, SeekOrigin.Begin);
                //req.Body.Position = 0;
                //using (StreamReader reader
                //          = new StreamReader(req.Body, Encoding.UTF8, true, 1024, true))
                //{
                //    bodyStr = await reader.ReadToEndAsync();
                //}
                //if (controllerName == "Authenticate")
                //{
                //    dynamic e = SanitizePasswords(bodyStr);

                //    bodyStr = JsonConvert.SerializeObject(e);

                //}

                //**Get Log service and entity info by refliction

                //Get target log entity by the traget controller name
                //Type? entityType = Type.GetType("CREDIT.Auth.Core.Entities.Logging." + controllerName + "Log,CREDIT.Auth.Core");

                //var logServiceWithGenericType = typeof(LogService<>).MakeGenericType(entityType);

                //dynamic service = Activator.CreateInstance(logServiceWithGenericType, new object[] { unitOfWork });
                //dynamic logEnitity = Activator.CreateInstance(entityType, new object[] {
                //    actionName
                //    , QueryString
                //    , bodyStr
                //    , DateTime.Now
                //    , ""
                //    ,GetLocalIPAddress()
                //    , GetServerIp(context)
                //    , GetUserExternalIp(context)
                //    , ""
                //    , ""
                //    , error?.Message, error?.ToString()
                //,""}
                //);


                //finally call service.create to insert the log
                //await service.Create(logEnitity, new CancellationToken());


                //throw new Exception("*_* Error *_*");
                //****
                //var dateAfter = DateTime.Now;
                //using (var scope = _serviceProvider.CreateScope())
                //{
                //    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                //    mediator.Publish(new AuthLogEvent
                //    {
                //        Log = logEnitity
                //    }, new CancellationToken());

                //    //SendDelayWarningEmail(dateBefore, dateAfter);
                //}
                if (context.Response.HasStarted)
                {
                    Log.Warning("The response has already started, cannot modify the response for error: {ErrorMessage}", error.Message);
                    return;
                }

                context.Response.Clear();
                context.Response.ContentType = "application/json";

                switch (error)
                {
                    case AppException e:
                        {
                            if (e.ErrorNumber == CREDIT.Auth.Core.Enum.AuthExceptionEnum.UserNotLoggedIn)
                                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            else
                                context.Response.StatusCode = StatusCodes.Status400BadRequest;

                            var badRequest = new BadRequestResult
                            {
                                ErrorMsg = ((AppException)error).ErrorMessage,
                                ErrorNo = ((int)((AppException)error).ErrorNumber),

                            };

                            Log.Error(error, $"actionName: {actionName} queryString: {QueryString} ErrorNumber:{e.ErrorNumber.ToString()} ErrorMessage: {((AppException)error).ErrorMessage}");

                            await context.Response.WriteAsJsonAsync(badRequest);                            
                            await context.Response.Body.FlushAsync();

                            return;

                        }
                    default:
                        {
                            Log.Error(error, $"actionName: {actionName} queryString: {QueryString}");

                            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                            await context.Response.WriteAsync("Internal Server Error");                            
                            await context.Response.Body.FlushAsync();

                            return;

                        }
                }
            }
            finally
            {
                // Always ensure the original stream is restored
                context.Response.Body = originalBodyStream;
            }
        }

        //private void SendDelayWarningEmail(DateTime dateBefore, DateTime dateAfter)
        //{
        //    using (var scope = _serviceProvider.CreateScope())
        //    {
        //        var setting = scope.ServiceProvider.GetRequiredService<AuthAppSettingsConfiguration>();
        //        if (dateAfter.Subtract(dateBefore).TotalSeconds > setting.MailSettings.MaxRequestTime)
        //        {
        //            var input = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create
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

        //            var emailService = scope.ServiceProvider.GetRequiredService<IAuthEmailNotification>();
        //            emailService.SendMailAsync(input, new CancellationToken());
        //        }
        //    }
        //}

        private static dynamic SanitizePasswords(string bodyStr)
        {
            if (string.IsNullOrEmpty(bodyStr))
                return null;

            dynamic e = string.Empty;
            try
            {
                e = JsonConvert.DeserializeObject<dynamic>(bodyStr);
                if (e["password"] != null)
                    e["password"] = "********";
                if (e["newPassword"] != null)
                    e["newPassword"] = "********";
                if (e["confirmPassword"] != null)
                    e["confirmPassword"] = "********";
                if (e["oldPassword"] != null)
                    e["oldPassword"] = "********";
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
            }

            return e;
        }

        public static string GetServerIp(HttpContext context)
        {
            try
            {
                IPAddress ipAddressString = context.Connection.LocalIpAddress;
                string REMOTE_ADDR = context.GetServerVariable("REMOTE_ADDR");
                string LOCAL_ADDR = context.GetServerVariable("LOCAL_ADDR");
                string SERVER_ADDR = context.GetServerVariable("SERVER_ADDR");
                string REMOTE_HOST = context.GetServerVariable("REMOTE_HOST");

                string result = "LocalIpAddress: " + ipAddressString.ToString();
                result += "  REMOTE_ADDR: " + REMOTE_ADDR + "  LOCAL_ADDR:" + LOCAL_ADDR
                    + "  SERVER_ADDR:" + SERVER_ADDR + "  REMOTE_HOST:" + REMOTE_HOST;

                return result;
            }
            catch (Exception e)
            {
                return "";
            }
        }
        public static string GetLocalIPAddress()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {

                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
                return "";
            }
            catch (Exception e)
            {
                return "";
            }
        }

        public static string GetUserExternalIp(HttpContext context)
        {
            try
            {
                IPAddress remoteIpAddress = context.Connection.RemoteIpAddress;
                string result = "";
                if (remoteIpAddress != null)
                {
                    // If we got an IPV6 address, then we need to ask the network for the IPV4 address 
                    // This usually only happens when the browser is on the same machine as the server.
                    if (remoteIpAddress.AddressFamily == AddressFamily.InterNetworkV6)
                    {
                        remoteIpAddress = Dns.GetHostEntry(remoteIpAddress).AddressList
                            .First(x => x.AddressFamily == AddressFamily.InterNetwork);
                    }
                    result = remoteIpAddress.ToString();
                }
                return result;
            }
            catch (Exception e)
            {
                return "";
            }
        }

        private async Task LogResponse(HttpContext context, MemoryStream responseBody, Stream originalResponseBody)
        {
            var responseContent = new StringBuilder();
            var controllerActionDescriptor = context?.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();
            var controllerName = controllerActionDescriptor?.ControllerName;
            var actionName = controllerActionDescriptor?.ActionName;

            string userAgent = context.Request.Headers["User-Agent"];
            var util = context.RequestServices.GetService<IAuthUtilities>();

            responseContent.AppendLine("");
            responseContent.AppendLine("=== Response Info ===");
            responseContent.AppendLine($"event_type = {controllerName}, event_name = {actionName}");
            responseContent.AppendLine($"method = {context.Request.Method.ToUpper()}");

            responseContent.AppendLine("-- headers");
            foreach (var (headerKey, headerValue) in context.Response.Headers)
            {
                responseContent.AppendLine($"header = {headerKey}    value = {headerValue}");
            }

            responseContent.AppendLine("-- body");
            responseBody.Position = 0;
            var content = await new StreamReader(responseBody).ReadToEndAsync();
            responseContent.AppendLine($"body = {content}");
            responseBody.Position = 0;
            await responseBody.CopyToAsync(originalResponseBody);
            context.Response.Body = originalResponseBody;

            Log.Information(responseContent.ToString());
        }

        private async Task LogRequest(HttpContext context)
        {
            var requestContent = new StringBuilder();

            var controllerActionDescriptor = context?.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();
            var controllerName = controllerActionDescriptor?.ControllerName;
            var actionName = controllerActionDescriptor?.ActionName;

            string userAgent = context.Request.Headers["User-Agent"];
            var util = context.RequestServices.GetService<IAuthUtilities>();

            requestContent.AppendLine($"event_type = {controllerName}, event_name = {actionName}");
            requestContent.AppendLine($"method = {context.Request.Method.ToUpper()}");
            requestContent.AppendLine($"path = {context.Request.Path}");
            requestContent.AppendLine($"device id = {context.User.FindFirst("DeviceId")?.Value} device name = {util.GetDeviceName()}");

            requestContent.AppendLine("-- headers");
            foreach (var (headerKey, headerValue) in context.Request.Headers)
            {
                requestContent.AppendLine($"header = {headerKey}    value = {headerValue}");
            }

            requestContent.AppendLine("-- body");
            context.Request.EnableBuffering();
            var requestReader = new StreamReader(context.Request.Body);
            var content = await requestReader.ReadToEndAsync();
            dynamic e = SanitizePasswords(content);

            requestContent.AppendLine($"body = {e}");

            Log.Information(requestContent.ToString());
            context.Request.Body.Position = 0;
        }
    }

    public class BadRequestResult
    {
        public string ErrorMsg { get; set; }
        public int ErrorNo { get; set; }

    }
}
