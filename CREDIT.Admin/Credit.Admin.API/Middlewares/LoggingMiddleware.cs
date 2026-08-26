using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Global;
using CREDIT.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Utilities;
using Serilog;

namespace Credit.Admin.API.Middlewares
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

        public async Task Invoke(HttpContext context)
        {
            var dateBefore = DateTime.Now;
            try
            {

                await ExceptionLog.LogRequest(context);

                await _next.Invoke(context);
                var dateAfter = DateTime.Now;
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

                //if (controllerName == "Authenticate")
                //{
                //    dynamic e = SanitizePasswords(bodyStr);
                //    bodyStr = JsonConvert.SerializeObject(e);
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

        //private static dynamic SanitizePasswords(string bodyStr)
        //{
        //    if (string.IsNullOrEmpty(bodyStr))
        //        return null;

        //    dynamic e = string.Empty;
        //    try
        //    {
        //        e = JsonConvert.DeserializeObject<dynamic>(bodyStr);
        //        if (e["password"] != null)
        //            e["password"] = "********";
        //        if (e["newPassword"] != null)
        //            e["newPassword"] = "********";
        //        if (e["confirmPassword"] != null)
        //            e["confirmPassword"] = "********";
        //        if (e["oldPassword"] != null)
        //            e["oldPassword"] = "********";
        //    }
        //    catch (Exception ex)
        //    {
        //        Serilog.Log.Error(ex.ToString());
        //    }

        //    return e;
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

        //    string userAgent = context.Request.Headers["User-Agent"];            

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
        //    dynamic e = SanitizePasswords(content);

        //    requestContent.AppendLine($"body = {e}");

        //    Log.Information(requestContent.ToString());
        //    context.Request.Body.Position = 0;
        //}
    }    
}
