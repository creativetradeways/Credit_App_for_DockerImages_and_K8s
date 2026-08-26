using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.DependencyInjection;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.UnitOfWork;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Utilities;
using Serilog;
using CREDIT.Integration.Core.Enum;

namespace CREDIT.Integration.Api.Middlewares
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public LoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await LogRequest(context);
                await _next.Invoke(context);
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
                var QueryString = req?.QueryString.Value?.ToString();

                // get request body 
                string bodyStr;
                req.EnableBuffering();
                req.Body.Seek(0, SeekOrigin.Begin);
                req.Body.Position = 0;
                using (StreamReader reader
                          = new StreamReader(req.Body, Encoding.UTF8, true, 1024, true))
                {
                    bodyStr = await reader.ReadToEndAsync();
                }
                if (controllerName == "Authenticate")
                {
                    dynamic e = SanitizePasswords(bodyStr);

                    bodyStr = JsonConvert.SerializeObject(e);
                }
                switch (error)
                {
                    case AppException e:
                        {
                            context.Response.Clear();
                            context.Response.ContentType = "text/plain";

                            if (e.ErrorNumber == ExceptionEnum.UserNotLoggedIn)
                                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            else
                                context.Response.StatusCode = StatusCodes.Status400BadRequest;

                            await context.Response.WriteAsJsonAsync(
                                new BadRequestResult
                                {
                                    ErrorMsg = ((AppException)error).ErrorMessage,
                                    ErrorNo = ((int)((AppException)error).ErrorNumber)
                                });
                            Log.Error(error, $"actionName: {actionName} queryString: {QueryString} bodyStr: {bodyStr} ErrorType:{e.ErrorNumber.ToString()} ErrorMessage: {((AppException)error).ErrorMessage}");
                            return;

                        }
                    default:
                        {
                            context.Response.Clear();
                            context.Response.ContentType = "text/plain";
                            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                            await context.Response.WriteAsync("Internal Server Error");
                            Log.Error(error, $"actionName: {actionName} queryString: {QueryString} bodyStr: {bodyStr}");
                            return;

                        }
                }
            }
        }

        private static dynamic SanitizePasswords(string bodyStr)
        {
            if (string.IsNullOrEmpty(bodyStr))
                return null;


            dynamic e = JsonConvert.DeserializeObject<dynamic>(bodyStr);
            if (e["password"] != null)
                e["password"] = "********";
            if (e["newPassword"] != null)
                e["newPassword"] = "********";
            if (e["confirmPassword"] != null)
                e["confirmPassword"] = "********";
            if (e["oldPassword"] != null)
                e["oldPassword"] = "********";
            return e;
        }

        //public static string GetServerIp(HttpContext context)
        //{
        //    try
        //    {
        //        IPAddress ipAddressString = context.Connection.LocalIpAddress;
        //        string REMOTE_ADDR = context.GetServerVariable("REMOTE_ADDR");
        //        string LOCAL_ADDR = context.GetServerVariable("LOCAL_ADDR");
        //        string SERVER_ADDR = context.GetServerVariable("SERVER_ADDR");
        //        string REMOTE_HOST = context.GetServerVariable("REMOTE_HOST");

        //        string result = "LocalIpAddress: " + ipAddressString.ToString();
        //        result += "  REMOTE_ADDR: " + REMOTE_ADDR + "  LOCAL_ADDR:" + LOCAL_ADDR
        //            + "  SERVER_ADDR:" + SERVER_ADDR + "  REMOTE_HOST:" + REMOTE_HOST;

        //        return result;
        //    }
        //    catch (Exception e)
        //    {
        //        return "";
        //    }
        //}
        //public static string GetLocalIPAddress()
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

        private async Task LogRequest(HttpContext context)
        {
            var requestContent = new StringBuilder();

            var controllerActionDescriptor = context?.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();
            var controllerName = controllerActionDescriptor?.ControllerName;
            var actionName = controllerActionDescriptor?.ActionName;

            string userAgent = context.Request.Headers["User-Agent"];
            var util = context.RequestServices.GetService<IUtilities>();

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
