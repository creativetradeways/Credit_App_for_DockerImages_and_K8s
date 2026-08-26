using Microsoft.AspNetCore.Http;
using Serilog.Context;
using System.Linq;
using System.Threading.Tasks;

namespace CREDIT.Auth.API.Middlewares
{
    public class LogUserDataMiddleware
    {
        private readonly RequestDelegate next;

        public LogUserDataMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public Task Invoke(HttpContext context)
        {
            LogContext.PushProperty("UserName", context.User.Identities.FirstOrDefault().FindFirst("UserName")?.Value); 
            LogContext.PushProperty("UserId", context.User.Identities.FirstOrDefault().FindFirst("userId")?.Value);
            LogContext.PushProperty("SessionId", context.User.FindFirst("SessionId")?.Value);
            LogContext.PushProperty("DeviceId", context.User.FindFirst("DeviceId")?.Value);
            LogContext.PushProperty("UserTypeId", context.User.FindFirst("UserTypeId")?.Value);
            
            return next(context);
        }
    }
}
