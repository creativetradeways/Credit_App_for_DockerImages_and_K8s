
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Serilog;
using CREDIT.Core;
using CREDIT.Core.Global;
using CREDIT.Core.Enum;

namespace Credit.Dashboard.Reports.Server.Middlewares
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

        public async Task Invoke(HttpContext context )
        {
            try
            {               
                await _next.Invoke(context);
            }
            catch (Exception error)
            {                
                Log.Error(error.ToString());

                var controllerActionDescriptor = context?
                  .GetEndpoint()?
                  .Metadata
                  .GetMetadata<ControllerActionDescriptor>();

                //get controllerName & actionName
                var controllerName = controllerActionDescriptor?.ControllerName;
                var actionName = controllerActionDescriptor?.ActionName;

                ////get QueryString
                var req = context?.Request;
                var queryString = req?.QueryString.Value?.ToString();

                switch (error)
                {
                    case AppException e:
                        {
                            context.Response.Clear();
                            context.Response.ContentType = "text/plain";

                            if (e.ErrorNumber == CREDIT.Core.Enum.ExceptionEnum.UserNotLoggedIn)
                                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            else
                                context.Response.StatusCode = StatusCodes.Status400BadRequest;

                            await context.Response.WriteAsJsonAsync(
                                new BadRequestResult
                                {
                                    ErrorMsg = ((AppException)error).ErrorMessage,
                                    ErrorNo = ((int)((AppException)error).ErrorNumber)
                                });
                            //Log.Error(error, $"actionName: {actionName} queryString: {queryString} bodyStr: {bodyStr} ErrorType:{e.ErrorNumber.ToString()} ErrorMessage: {((AppException)error).ErrorMessage}");
                            return;

                        }
                    default:
                        {
                            context.Response.Clear();
                            context.Response.ContentType = "text/plain";
                            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                            await context.Response.WriteAsync("Internal Server Error" + error.ToString());
                            //Log.Error(error, $"actionName: {actionName} queryString: {queryString} bodyStr: {bodyStr}");
                            return;

                        }
                }

            }
        }

    }
    public class BadRequestResult
    {
        public string ErrorMsg { get; set; }
        public int ErrorNo { get; set; }

    }

}
