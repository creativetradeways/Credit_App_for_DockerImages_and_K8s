using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace NQDI.Admin.API
{
    public class Utilities
    {
        public static void GetJwtClaims(
            AuthorizationFilterContext context, 
            ref string EmailAddress, 
            ref string PhoneNumber, 
            ref string ClientId, 
            ref string SessionId, 
            ref string ClientDateOfBirth,
            ref string UserTypeId)
        {
            var identity = context.HttpContext.User.Identity as ClaimsIdentity;
            if (identity != null)
            {
                EmailAddress = identity.FindFirst("Email").Value;
                PhoneNumber = identity.FindFirst("MobileNumber").Value;
                ClientId = identity.FindFirst("ClientId").Value;
                SessionId = identity.FindFirst("SessionId").Value;
                ClientDateOfBirth = identity.FindFirst("ClientDateOfBirth").Value;
                UserTypeId = identity.FindFirst("UserTypeId").Value;
            }
        }

        public static void GetJwtClaims(
            HttpContext context, 
            ref string EmailAddress, 
            ref string PhoneNumber, 
            ref string ClientId, 
            ref string SessionId, 
            ref string ClientDateOfBirth,            
            ref string UserTypeId)
        {
            var identity = context.User.Identity as ClaimsIdentity;
            if (identity != null)
            {
                EmailAddress = identity.FindFirst("Email").Value;
                PhoneNumber = identity.FindFirst("MobileNumber").Value;
                ClientId = identity.FindFirst("ClientId").Value;
                SessionId = identity.FindFirst("SessionId").Value;
                ClientDateOfBirth = identity.FindFirst("ClientDateOfBirth").Value;
                UserTypeId = identity.FindFirst("UserTypeId").Value;
            }
        }
    }
}
