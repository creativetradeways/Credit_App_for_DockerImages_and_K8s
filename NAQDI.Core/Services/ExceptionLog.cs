using CREDIT.Core.Global;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Serilog;
using CREDIT.Core.Dto;
using System.IO;
using Microsoft.AspNetCore.Mvc.Controllers;
using BadRequestResult = CREDIT.Core.Dto.BadRequestResult;

namespace CREDIT.Core.Services
{
    public class ExceptionLog
    {
        public static async Task LogAndReturnAppEcxeption(HttpContext context, Exception error, string actionName, string queryString, AppException e)
        {
            context.Response.Clear();
            context.Response.ContentType = "text/plain";

            if (e.ErrorNumber == Core.Enum.ExceptionEnum.UserNotLoggedIn)
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            else
                context.Response.StatusCode = StatusCodes.Status400BadRequest;

            await context.Response.WriteAsJsonAsync(
                new BadRequestResult
                {
                    ErrorMsg = ((AppException)error).ErrorMessage,
                    ErrorNo = ((int)((AppException)error).ErrorNumber)
                });
            Log.Error(error, $"actionName: {actionName} queryString: {queryString} ErrorNumber:{e.ErrorNumber.ToString()} ErrorMessage: {((AppException)error).ErrorMessage}");
            return;
        }
        public static async Task LogException(HttpContext context, Exception error, string actionName, string queryString)
        {
            context.Response.Clear();
            context.Response.ContentType = "text/plain";
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsync(GlobalInfo.Lang.ToLower() == "en" ? "Internal Server Error" : "حدث خطأ ما");
            Log.Error(error, $"actionName: {actionName} queryString: {queryString} ErrorMessage: Internal Server Error");
        }

        public static async Task<string> GetRequestBody(HttpRequest req)
        {
            string bodyStr;
            req.EnableBuffering();
            req.Body.Seek(0, SeekOrigin.Begin);
            req.Body.Position = 0;
            using (StreamReader reader = new StreamReader(req.Body, Encoding.UTF8, true, 1024, true))
            {
                bodyStr = await reader.ReadToEndAsync();
            }

            return bodyStr;
        }

        public static async Task LogRequest(HttpContext context)
        {
            var requestContent = new StringBuilder();
            var controllerActionDescriptor = context?.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();
            var controllerName = controllerActionDescriptor?.ControllerName;
            var actionName = controllerActionDescriptor?.ActionName;

            requestContent.AppendLine($"event_type = {controllerName}, event_name = {actionName}");
            requestContent.AppendLine($"method = {context.Request.Method.ToUpper()}");
            requestContent.AppendLine($"path = {context.Request.Path}");

            requestContent.AppendLine("-- headers");
            foreach (var (headerKey, headerValue) in context.Request.Headers)
            {
                requestContent.AppendLine($"header = {headerKey}    value = {headerValue}");
            }

            requestContent.AppendLine("-- body");
            context.Request.EnableBuffering();
            var requestReader = new StreamReader(context.Request.Body);
            var content = await requestReader.ReadToEndAsync();
            requestContent.AppendLine($"body = {content}");

            Log.Information(requestContent.ToString());
            context.Request.Body.Position = 0;
        }

        //private void SendDelayWarningEmail(DateTime dateBefore, DateTime dateAfter)
        //{
        //    using (var scope = _serviceProvider.CreateScope())
        //    {
        //        var setting = scope.ServiceProvider.GetRequiredService<AuthAppSettingsConfiguration>();
        //        if (dateAfter.Subtract(dateBefore).TotalSeconds > setting.MailSettings.MaxRequestTime)
        //        {
        //            var input = AuthSendEmailInputDto.Create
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
    }
}
