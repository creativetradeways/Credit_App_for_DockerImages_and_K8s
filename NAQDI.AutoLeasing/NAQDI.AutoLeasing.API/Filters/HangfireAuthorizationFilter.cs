using Hangfire.Annotations;
using Hangfire.Dashboard;

namespace CREDIT.AutoLeasing.API.Filters
{
    public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            return true;
            //var globalInfo = context.GetHttpContext().RequestServices.GetService<GlobalInfo>();
            //return globalInfo?.UserId != null;
            //var httpContext = context.GetHttpContext();

            // Allow all authenticated users to see the Dashboard (potentially dangerous).
            //return httpContext.User.Identities.FirstOrDefault()?.user.IsAuthenticated ?? false;
            //return httpContext.User.FindFirst("SessionId")?.Value == null ? false : true; 
        }
    }
}
