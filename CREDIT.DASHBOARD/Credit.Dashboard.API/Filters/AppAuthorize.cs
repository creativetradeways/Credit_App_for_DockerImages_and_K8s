using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Core.Helpers;
using Credit.Shared.Services;
using CREDIT.Dashboard.Application;
using Credit.Shared.Helpers;

namespace Credit.Dashboard.API.Filters
{
    //Extenting from AuthorizeAttribute or Attribute is upto user choice.
    //You can consider using AuthorizeAttribute if you want to use the predefined properties and functions from Authorize Attribute.
    public class AppAuthorize : AuthorizeAttribute, IAsyncAuthorizationFilter
    {
        public string Permissions { get; set; } //Permission string to get from controller

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (!context.HttpContext.User.Identity.IsAuthenticated)
            {
                HttpOnlyCookie.DeleteCookie(context.HttpContext);
                HttpOnlyCookie.SetUnauthorizedForContext(context);
                return;
            }

            var identity = context.HttpContext.User.Identities.FirstOrDefault();
            if (identity == null)
            {
                HttpOnlyCookie.Logout(context);
                return;
            }

            var userName = identity.FindFirst("userName")?.Value;
            //var userId = identity.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userName))
            {
                HttpOnlyCookie.Logout(context);
                return;
            }

            var lang = context.HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "lang").Value.ToString();
            var channel = context.HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "channel").Value.ToString();

            var globalInfo = context.HttpContext.RequestServices.GetService<GlobalInfo>();
            var globalInfo_integration = context.HttpContext.RequestServices.GetService<CREDIT.Integration.Core.Global.GlobalInfo>();

            if (globalInfo == null || globalInfo_integration == null)
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Result = new ObjectResult("GlobalInfo services not available");
                return;
            }

            var cache = context.HttpContext.RequestServices.GetService<IRedisCacheService<GlobalInfo>>();

            var sessionId = context.HttpContext.User.FindFirst("SessionId")?.Value;
            if (string.IsNullOrEmpty(sessionId))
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

            //var unitOfWork = context.HttpContext.RequestServices.GetService<IUnitOfWork>();

            string emailAddress = string.Empty, phoneNumber = string.Empty, clientId = string.Empty,
                       SessionId = string.Empty, clientDateOfBirth = string.Empty, userTypeId = string.Empty;
            int? providerId = 0;

            Utilities.GetJwtClaims(context, ref emailAddress, ref phoneNumber, ref clientId, ref SessionId, ref clientDateOfBirth, ref providerId, ref userTypeId);

            if (userTypeId != ((int)Constants.ProviderUser).ToString() &&
                userTypeId != ((int)Constants.ProviderAdminUser).ToString()&&
                userTypeId != ((int)Constants.ProviderSalesEmployeeUser).ToString() &&
                userTypeId != ((int)Constants.ProviderSalesManagerUser).ToString())
            {
                HttpOnlyCookie.Logout(context);
                return;
            }

            globalInfo.SetValues(userName, cachedUser.UserId, emailAddress, phoneNumber, clientId, sessionId, clientDateOfBirth, providerId, Convert.ToInt32(userTypeId));
            globalInfo_integration.SetValues(userName, cachedUser.UserId, lang, channel, emailAddress, phoneNumber, clientId, sessionId, clientDateOfBirth);


            return;
        }


    }
}