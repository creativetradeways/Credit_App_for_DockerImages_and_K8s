using Hangfire.Dashboard;

namespace CREDIT.Auth.API.Filters
{
    public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
    {

        public bool Authorize(DashboardContext context)
        {
            //var httpContext = context.GetHttpContext();
            return true;

            // Allow all authenticated users to see the Dashboard (potentially dangerous).
            //return httpContext.User.Identities.FirstOrDefault()?.user.IsAuthenticated ?? false;
            //return httpContext.User.FindFirst("SessionId")?.Value == null ? false : true; 
        }
    }
}
