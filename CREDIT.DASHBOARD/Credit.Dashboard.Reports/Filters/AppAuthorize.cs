using System;
using System.Linq;
using System.Threading.Tasks;
using Credit.Shared.Helpers;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;


namespace Credit.Dashboard.Reports.Server.Filters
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
				var identity = context.HttpContext.User.Identities.FirstOrDefault();
				if (identity == null)
				{
					context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
					context.Result = new UnauthorizedResult();
					return;
				}

				var userName = identity.FindFirst("userName")?.Value;
				var userId = identity.FindFirst("userId")?.Value;
				if (string.IsNullOrEmpty(userName))
				{
					context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
					context.Result = new UnauthorizedResult();
					return;
				}

                var cache = context.HttpContext.RequestServices.GetService<IRedisCacheService<GlobalInfo>>();

                var sessionId = context.HttpContext.User.FindFirst("SessionId")?.Value;
                if (string.IsNullOrEmpty(sessionId))
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Result = new UnauthorizedResult();
                    return;
                }

                //var cachedUser = await cache.GetAsync("Session" + sessionId);
                var cachedUser = await cache.GetAsync(UserSession.GetUserSession(userName, sessionId));


                if (cachedUser == null)
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Result = new UnauthorizedResult();
                    return;
                }

                string emailAddress = string.Empty, phoneNumber = string.Empty, clientId = string.Empty,
					   SessionId = string.Empty, clientDateOfBirth = string.Empty;
				int providerId = 0;
				int? userTypeId = 0;
				Utilities.GetJwtClaims(context, ref emailAddress, ref phoneNumber, ref clientId, ref SessionId, ref clientDateOfBirth, ref providerId, ref userTypeId);
				Constants.ProviderId = providerId;

            }

			return;
		}

	}
}