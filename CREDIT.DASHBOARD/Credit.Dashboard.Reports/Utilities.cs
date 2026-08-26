using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Security.Claims;

namespace Credit.Dashboard.Reports.Server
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
            ref int ProviderId, 
            ref int? UserTypeId)
        {
            var identity = context.HttpContext.User.Identity as ClaimsIdentity;
            if (identity != null)
            {
                EmailAddress = identity.FindFirst("Email").Value;
                PhoneNumber = identity.FindFirst("MobileNumber").Value;
                ClientId = identity.FindFirst("ClientId").Value;
                SessionId = identity.FindFirst("SessionId").Value;
                ClientDateOfBirth = identity.FindFirst("ClientDateOfBirth").Value;
				var providerIdClaim = identity.FindFirst("ProviderId")?.Value;
				ProviderId = string.IsNullOrEmpty(providerIdClaim) ? 0 : Convert.ToInt32(providerIdClaim);
				var UserTypeIdClaim = identity.FindFirst("UserTypeId").Value;
                UserTypeId = string.IsNullOrEmpty(UserTypeIdClaim) ? (int?)null : Convert.ToInt32(UserTypeIdClaim);
			}
		}
    }
}
