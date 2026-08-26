using Credit.Shared.Enum;
using Credit.Shared.Helpers;
using Credit.Shared.Services;
using CREDIT.Auth.Application.Services;
using CREDIT.Auth.Infrastructure.Migrations;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;


namespace NQDI.Admin.API.Filters
{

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

            var lang = context.HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "lang").Value;
            var channel = context.HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "channel").Value;

            var sessionId = context.HttpContext.User.FindFirst("SessionId")?.Value;
            if (string.IsNullOrEmpty(sessionId))
            {
                HttpOnlyCookie.Logout(context);
                return;
            }

            var cache = context.HttpContext.RequestServices.GetService<IRedisCacheService<GlobalInfo>>();

            //var cachedUser = await cache.GetAsync("Session" + sessionId);


            var cachedUser = await cache.GetAsync(UserSession.GetUserSession(userName, sessionId));


            if (cachedUser == null)
            {
                HttpOnlyCookie.Logout(context);
                return;
            }

            var globalInfo = context.HttpContext.RequestServices.GetService<GlobalInfo>();

            //var unitOfWork = context.HttpContext.RequestServices.GetService<IUnitOfWork>();

            var id = context.HttpContext.User.FindFirst("SessionId")?.Value;
            if (id == null)
            {
                HttpOnlyCookie.Logout(context);
                return;
            }

            string EmailAddress = string.Empty, PhoneNumber = string.Empty, ClientId = string.Empty, Token = string.Empty,
                SessionId = string.Empty, ClientDateOfBirth = string.Empty, UserTypeId = string.Empty;

            Utilities.GetJwtClaims(context, ref EmailAddress, ref PhoneNumber, ref ClientId, ref SessionId, ref ClientDateOfBirth, ref UserTypeId);

            if(UserTypeId != ((int)Constants.CreditAdminUser).ToString()&& UserTypeId != ((int)Constants.FinanceUserDashboard).ToString())
            {
                HttpOnlyCookie.Logout(context);
                return;
            }
            //globalInfo.SetValues(userName, userId, EmailAddress, PhoneNumber, ClientId, SessionId, ClientDateOfBirth);
            globalInfo.SetValues(userName, cachedUser.UserId, EmailAddress, PhoneNumber, ClientId, sessionId, ClientDateOfBirth,0, cachedUser.UserTypeId);
            return;
        }
    }

    ////Extenting from AuthorizeAttribute or Attribute is upto user choice.
    ////You can consider using AuthorizeAttribute if you want to use the predefined properties and functions from Authorize Attribute.
    //public class AppAuthorize : AuthorizeAttribute, IAsyncAuthorizationFilter
    //{
    //	public string Permissions { get; set; } //Permission string to get from controller
    //	public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    //	{
    //		//The below line can be used if you are reading permissions from token
    //		//var permissionsFromToken=context.HttpContext.User.Claims.Where(x=>x.Type=="Permissions").Select(x=>x.Value).ToList()
    //		//Identity.Name will have windows logged in user id, in case of Windows Authentication
    //		//Indentity.Name will have user name passed from token, in case of JWT Authenntication and having claim type "ClaimTypes.Name"
    //		var userName = context.HttpContext.User.Identity.Name;
    //		var userId = context.HttpContext.User.Identities.FirstOrDefault().FindFirst("userId").Value;
    //		//var allowedBranchs = context.HttpContext.User.Identities.FirstOrDefault().FindFirst("branchs").Value;
    //		//var branch = context.HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "branch").Value;
    //		var lang = context.HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "lang").Value;
    //		var productTypeId = context.HttpContext.Request.Headers.FirstOrDefault(x => x.Key=="producttypeid").Value;
    //		//var productTypeId = string.IsNullOrEmpty(productType.ToString()) ? (int?)null : int.Parse(productType);
    //		//check if header branch not in allowed branches
    //		//var allowedBranchsArray = allowedBranchs.Split(',');
    //		//         if (!string.IsNullOrEmpty(branch) && !allowedBranchs.Contains(branch))
    //		//         {
    //		//             context.Result = new UnauthorizedResult();
    //		//             return;
    //		//         }
    //		var globalInfo = context.HttpContext.RequestServices.GetService<GlobalInfo>();
    //		globalInfo.SetValues(userName, userId, lang, productTypeId);
    //		var userManager = context.HttpContext.RequestServices.GetService<ApplicationUserManager>();
    //		//check if user blocked
    //		if (await userManager.IsStopped(userId))
    //		{
    //			context.Result = new UnauthorizedResult();
    //			return;
    //		}
    //		var requiredPermissions = Permissions?.Split(','); //Multiple permissiosn can be received from controller, delimiter "," is used to get individual values
    //		bool hasAllowAnonymous = context.ActionDescriptor.EndpointMetadata
    //						.Any(em => em.GetType() == typeof(AllowAnonymousAttribute));
    //		if (!hasAllowAnonymous && requiredPermissions?.Length > 0)
    //		{
    //			var grantedPermissions = await userManager.GetUserPermission(globalInfo.UserId);
    //			if (!grantedPermissions.Any(x => requiredPermissions.Contains(x)))
    //			{
    //				context.Result = new UnauthorizedResult();
    //				return;
    //			}
    //		}
    //		return;
    //	}
    //}
}