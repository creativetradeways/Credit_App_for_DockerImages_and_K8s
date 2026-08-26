using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using CREDIT.Core.Global;
using CREDIT.Core.Entities.Users;
using CREDIT.Infrastructure.Service;
using System.Threading;
using System;
using CREDIT.Infrastructure.Helpers;
using CREDIT.Core.Services;

namespace CREDIT.PersonalLoan.API.Middlewares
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
            //var userService = context.RequestServices.GetService<IUserService>();

            var lang = context.Request.Headers.FirstOrDefault(x => x.Key == "lang").Value;
            var channel = context.Request.Headers.FirstOrDefault(x => x.Key == "channel").Value;
            var globalInfo = context.RequestServices.GetService<GlobalInfo>();
            //var globalInfo_integration = context.RequestServices.GetService<CREDIT.Integration.Core.Global.GlobalInfo>();

            globalInfo.SetValues(lang, channel);

            if (context.User.Identity.IsAuthenticated)
            {
                //var userName = context.User.Identity.Name;
                //var userId = context.User.Identities.FirstOrDefault().FindFirst("userId").Value;

                //var id = context.User.FindFirst("SessionId")?.Value;
                //if (id != null)
                //{

                //    //var cachedUser = await cache.Get(id);
                //    string EmailAddress = string.Empty, PhoneNumber = string.Empty, ClientId = string.Empty, Token = string.Empty,
                //        SessionId = string.Empty, ClientDateOfBirth = string.Empty, userTypeId = string.Empty;

                //    JWTReader.GetJwtClaims(context, ref EmailAddress, ref PhoneNumber, ref ClientId, ref SessionId, ref ClientDateOfBirth, ref userTypeId);

                //    globalInfo.SetValues(userName, userId, EmailAddress, PhoneNumber, ClientId, SessionId,
                //        ClientDateOfBirth, 0, Convert.ToInt32(userTypeId));

                //    globalInfo_integration.SetValues(userName, userId, lang, channel, EmailAddress, PhoneNumber, ClientId, SessionId, ClientDateOfBirth);

                //    User user = await userService.GetUserById(userId, new CancellationToken());
                //    if (user is null)
                //    {
                //        await userService.AddUser(userId, ClientId, PhoneNumber, EmailAddress, userName,
                //            ClientDateOfBirth, Convert.ToInt32(userTypeId), new CancellationToken());
                //    }
                //    else
                //    {
                //        if (user.PhoneNumber != PhoneNumber)
                //        {
                //            user.PhoneNumber = PhoneNumber;
                //        }
                //        if (user.UserName != userName)
                //        {
                //            user.UserName = userName;
                //        }
                //        await userService.UpdateUser(user, new CancellationToken());
                //    }

                //}

            }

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
