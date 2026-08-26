using Credit.Shared.Configurations;
using Microsoft.AspNetCore.Http;
using Serilog.Context;
using System.Linq;
using System.Threading.Tasks;

namespace CREDIT.PropertyLoan.API.Middlewares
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
            LoggingConfig.LogUserData(context);

            return next(context);
        }
    }
}
