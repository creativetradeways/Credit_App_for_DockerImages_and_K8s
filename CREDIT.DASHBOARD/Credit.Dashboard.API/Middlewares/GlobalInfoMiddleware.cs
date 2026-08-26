using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using CREDIT.Core.Global;

namespace Credit.Dashboard.API.Middlewares
{
    public class GlobalInfoMiddleware
    {
        private readonly RequestDelegate _next;

        public GlobalInfoMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var lang = context.Request.Headers.FirstOrDefault(x => x.Key == "lang").Value;
            var channel = context.Request.Headers.FirstOrDefault(x => x.Key == "channel").Value;
            var globalInfo = context.RequestServices.GetService<GlobalInfo>();
            globalInfo.SetValues(lang, channel);

            var culture = new CultureInfo("ar");
            var cultureQuery = context.Request.Headers["lang"];
            if (!string.IsNullOrWhiteSpace(cultureQuery))
                culture = new CultureInfo(cultureQuery);
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
            GlobalInfo.SetLang(CultureInfo.CurrentCulture.TwoLetterISOLanguageName);

            await _next(context);

        }

    }
}
