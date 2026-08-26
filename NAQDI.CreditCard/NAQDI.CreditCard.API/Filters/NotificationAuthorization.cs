using System;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;

namespace CREDIT.CreditCard.API.Filters
{

    public class NotificationAuthorizationAttribute : TypeFilterAttribute
    {
        public NotificationAuthorizationAttribute()
            : base(typeof(CustomAuthorizeFilter))
        {

        }
    }
    public class CustomAuthorizeFilter : IAuthorizationFilter
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;
        public CustomAuthorizeFilter(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            this._unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }
         
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var authHeader = AuthenticationHeaderValue.Parse(_httpContextAccessor.HttpContext.Request.Headers["Authorization"]);
            var credentialBytes = Convert.FromBase64String(authHeader.Parameter);
            var credentials = Encoding.UTF8.GetString(credentialBytes).Split(new[] { ':' }, 2);
            var username = credentials[0];
            var password = credentials[1];

            if (credentials == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            //var provider =  _unitOfWork.ProviderNotificationCredential.GetCredentialsByKey(username).Result;
            //if (provider == null)
            //{
            //    context.Result = new ForbidResult();
            //    throw new AppException(ExceptionEnum.RecordNotExist);
            //}
            //if (provider.ProviderPassword == password)
            //{
            //    return;
            //}
            //else
            //{
            //    context.Result = new UnauthorizedResult();
            //    return;
            //}
        }
    }


}
