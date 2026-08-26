using Hangfire.Dashboard;
using Microsoft.Extensions.DependencyInjection;
using CREDIT.Auth.Core.Global;
using System.Linq;

namespace CREDIT.PersonalLoan.API.Filters
{
    public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
    {

        public bool Authorize(DashboardContext context)
        {
            //var globalInfo = context.GetHttpContext().RequestServices.GetService<GlobalInfo>();
            //var httpContext = context.GetHttpContext();
            return true;
            //return globalInfo?.UserId != null;
            

            // Allow all authenticated users to see the Dashboard (potentially dangerous).
            //return httpContext.User.Identities.FirstOrDefault()?.user.IsAuthenticated ?? false;
           //return httpContext.User.FindFirst("SessionId")?.Value == null ? false : true; 
        }
    }
}
