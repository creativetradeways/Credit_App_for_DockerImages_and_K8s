using Credit.Shared.Enum;
using Credit.Shared.Helpers;
using Credit.Shared.Services;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Services;
using CREDIT.Infrastructure.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;

namespace Credit.Shared.Filters
{
    public class AuthenticationFilter
    {
        public static async Task DoAuthenticationFilter(AuthorizationFilterContext context)
        {
            //var userName = context.HttpContext.User.Identity.Name;
            var userName = context.HttpContext.User.Identities.FirstOrDefault().FindFirst("userName").Value;
            //var userId = context.HttpContext.User.Identities.FirstOrDefault().FindFirst("userId").Value; 
            var lang = context.HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "lang").Value;
            var channel = context.HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "channel").Value;

            var globalInfo = context.HttpContext.RequestServices.GetService<GlobalInfo>();
            var globalInfo_integration = context.HttpContext.RequestServices.GetService<CREDIT.Integration.Core.Global.GlobalInfo>();

            //var unitOfWork = context.HttpContext.RequestServices.GetService<IUnitOfWork>();        

            var cache = context.HttpContext.RequestServices.GetService<IRedisCacheService<GlobalInfo>>();

            var sessionId = context.HttpContext.User.FindFirst("SessionId")?.Value;
            if (sessionId == null)
            {
                HttpOnlyCookie.Logout(context);
                return;
            }

            //var cachedUser = await cache.GetAsync("Session" + sessionId);
            var cachedUser = await cache.GetAsync(UserSession.GetUserSession(userName, sessionId));
            if (cachedUser == null)
            {
                HttpOnlyCookie.Logout(context);
                return;
            }

            string EmailAddress = string.Empty, PhoneNumber = string.Empty, ClientId = string.Empty, Token = string.Empty, 
                SessionId = string.Empty, ClientDateOfBirth = string.Empty, userTypeId = string.Empty;

            JWTReader.GetJwtClaims(context, ref EmailAddress, ref PhoneNumber, ref ClientId, ref SessionId, ref ClientDateOfBirth, ref userTypeId);

            if (userTypeId != ((int)Constants.CreditUserType).ToString())
            {
                HttpOnlyCookie.Logout(context);
                return;
            }

            globalInfo.SetValues(userName, cachedUser.UserId, EmailAddress, PhoneNumber, ClientId, SessionId, ClientDateOfBirth, 0, Convert.ToInt32(userTypeId));
            globalInfo_integration.SetValues(userName, cachedUser.UserId, lang, channel, EmailAddress, PhoneNumber, ClientId, SessionId, ClientDateOfBirth);

            var userService = context.HttpContext.RequestServices.GetService<IUserService>();
            User user = await userService.GetUserByClientId(globalInfo.ClientId, CancellationToken.None);
            if (user is null)
            {
                await userService.AddUser(globalInfo.UserId, globalInfo.ClientId, globalInfo.PhoneNumber,
                    globalInfo.EmailAddress, globalInfo.UserName, globalInfo.ClientDateOfBirth, Convert.ToInt32(userTypeId), CancellationToken.None);
            }
            else
            {
                if (user.PhoneNumber != globalInfo.PhoneNumber)
                {
                    user.PhoneNumber = globalInfo.PhoneNumber;
                }
                if (user.UserName != globalInfo.UserName)
                {
                    user.UserName = globalInfo.UserName;
                }
                await userService.UpdateUser(user, CancellationToken.None);
            }
        }
    }
}
