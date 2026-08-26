using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Security.Claims;

namespace Credit.Dashboard.API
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
            ref int? ProviderId, 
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
				var providerIdClaim = identity.FindFirst("ProviderId")?.Value;
				ProviderId = string.IsNullOrEmpty(providerIdClaim) ? (int?)null : Convert.ToInt32(providerIdClaim);
				var UserTypeIdClaim = identity.FindFirst("UserTypeId").Value;
                UserTypeId = string.IsNullOrEmpty(UserTypeIdClaim) ? null : UserTypeIdClaim;
			}
		}
    }
}
