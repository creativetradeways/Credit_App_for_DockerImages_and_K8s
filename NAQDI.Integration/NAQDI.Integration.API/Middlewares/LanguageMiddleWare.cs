using Microsoft.AspNetCore.Http;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Core.Global;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace CREDIT.Integration.Api.Middlewares
{
    public class LanguageMiddleWare
    {

        private readonly RequestDelegate _next;

        public LanguageMiddleWare(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var culture = new CultureInfo("ar-SA");
            culture.DateTimeFormat.Calendar = new GregorianCalendar();

            var cultureQuery = context.Request.Headers["lang"];
            if (!string.IsNullOrWhiteSpace(cultureQuery))
            {
                culture = new CultureInfo(cultureQuery);
                culture.DateTimeFormat.Calendar = new GregorianCalendar();
            }

            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            GlobalInfo.lang = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
            
            var channel = context.Request.Headers.FirstOrDefault(x => x.Key == "channel").Value;
            GlobalInfo.Channel = channel;

            await _next(context);
        }
    }
}
