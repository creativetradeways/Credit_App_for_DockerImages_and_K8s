using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Credit.Shared.Services
{
    public class HttpOnlyCookie
    {
        public static void DeleteCookie(IHttpContextAccessor context)
        {
            context.HttpContext.Response.Cookies.Append("jwt", "",
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddDays(-1) // expired
                });
        }
        public static void DeleteCookie(HttpContext context)
        {
            context.Response.Cookies.Append("jwt", "",
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddDays(-1) // expired
                });
        }
        public static void SetUnauthorizedForContext(AuthorizationFilterContext context)
        {
            context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Result = new UnauthorizedResult();
        }

        public static void Logout(AuthorizationFilterContext context)
        {
            DeleteCookie(context.HttpContext);
            SetUnauthorizedForContext(context);
        }

    }
}
