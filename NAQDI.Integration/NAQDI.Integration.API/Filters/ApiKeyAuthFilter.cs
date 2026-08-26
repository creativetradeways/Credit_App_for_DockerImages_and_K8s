using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using CREDIT.Integration.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace CREDIT.Integration.API.Filters
{
    public class ApiKeyAuthFilter : AuthorizeAttribute, IAuthorizationFilter
    {
        public const string ApiKeyHeaderName = "X-API-Key";
        private readonly AppSettingsConfiguration _appSettings;

        public ApiKeyAuthFilter(AppSettingsConfiguration appSettings)
        {
            _appSettings = appSettings;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            string userApiKey = context.HttpContext.Request.Headers[ApiKeyHeaderName].ToString();
            if (string.IsNullOrWhiteSpace(userApiKey) || userApiKey != _appSettings.ApiKey)
            {
                context.Result = new UnauthorizedResult();
                return;
            }
        }
    }
}
