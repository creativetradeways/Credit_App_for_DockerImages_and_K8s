using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using CREDIT.Infrastructure.Helpers;
using CREDIT.Core.Services;
using Nest;
using Credit.Shared.Filters;
using Credit.Shared.Services;

namespace CREDIT.AutoLeasing.API.Filters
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


             await AuthenticationFilter.DoAuthenticationFilter(context);
            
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

            return;
        }

        
    }
}