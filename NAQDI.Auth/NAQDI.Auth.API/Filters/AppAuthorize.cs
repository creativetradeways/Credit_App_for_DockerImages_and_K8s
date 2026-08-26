using Credit.Shared.Helpers;
using Credit.Shared.Services;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CREDIT.Auth.API.Filters
{
    //Extenting from AuthorizeAttribute or Attribute is upto user choice.
    //You can consider using AuthorizeAttribute if you want to use the predefined properties and functions from Authorize Attribute.
    public class AppAuthorize : AuthorizeAttribute, IAsyncAuthorizationFilter
    {
        public string Permissions { get; set; } //Permission string to get from controller

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (context.HttpContext.User.Identity.IsAuthenticated)
            {
                var userName = context.HttpContext.User.Identity.Name;
                //var userId = context.HttpContext.User.Identities.FirstOrDefault().FindFirst("userId").Value;
                var lang = context.HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "lang").Value;
                var channel = context.HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "channel").Value;

                var globalInfo = context.HttpContext.RequestServices.GetService<GlobalInfo>();
                var globalInfo_integration = context.HttpContext.RequestServices.GetService<CREDIT.Integration.Core.Global.GlobalInfo>();

                var cache = context.HttpContext.RequestServices.GetService<IRedisCacheService<GlobalInfo>>();


                var sessionId = context.HttpContext.User.FindFirst("SessionId")?.Value;
                if (sessionId == null)
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Result = new UnauthorizedResult();
                    return;

                }

                //var cachedUser = await cache.GetAsync("Session" + sessionId);

                if (userName is null) 
                {

                    var identity = context.HttpContext.User.Identities.FirstOrDefault();
                    if (identity == null)
                    {
                        HttpOnlyCookie.Logout(context);
                        return;
                    }

                     userName = identity.FindFirst("userName")?.Value;
                }

                var cachedUser = await cache.GetAsync(UserSession.GetUserSession(userName, sessionId));
                if (cachedUser == null)
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Result = new UnauthorizedResult();
                    return;
                }

                string EmailAddress = string.Empty, PhoneNumber = string.Empty, ClientId = string.Empty, Token = string.Empty,
                    SessionId = string.Empty, ClientDateOfBirth = string.Empty;

                int userTypeId = 0,providerId=0;
                Utilities.GetJwtClaims(context, ref EmailAddress, ref PhoneNumber, ref ClientId, ref SessionId, ref ClientDateOfBirth,ref providerId, ref userTypeId);

                globalInfo.SetValues(userName, cachedUser.UserId, lang, channel, EmailAddress, PhoneNumber, ClientId, SessionId, ClientDateOfBirth, Convert.ToInt32(providerId), Convert.ToInt32(userTypeId));
                globalInfo_integration.SetValues(userName, cachedUser.UserId, lang, channel, EmailAddress, PhoneNumber, ClientId, SessionId, ClientDateOfBirth);

                //var userManager = context.HttpContext.RequestServices.GetService<ApplicationUserManager>();

                //var requiredPermissions = Permissions?.Split(','); //Multiple permissiosn can be received from controller, delimiter "," is used to get individual values

                //bool hasAllowAnonymous = context.ActionDescriptor.EndpointMetadata
                //                .Any(em => em.GetType() == typeof(AllowAnonymousAttribute));

                //if (!hasAllowAnonymous && requiredPermissions?.Length > 0)
                //{
                //    var grantedPermissions = await userManager.GetUserPermission(globalInfo.UserId, globalInfo.TenantId);
                //    if(!grantedPermissions.Any(x=> requiredPermissions.Contains(x)))
                //    {
                //        context.Result = new UnauthorizedResult();
                //        return;
                //    }
                //}
            }
            return;
        }

    }
}