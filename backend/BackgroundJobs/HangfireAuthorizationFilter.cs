using Hangfire.Dashboard;

namespace FixIt.Api.BackgroundJobs;

public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();

        if (httpContext.RequestServices.GetRequiredService<IHostEnvironment>().IsDevelopment())
        {
            return true;
        }

        return httpContext.User.Identity?.IsAuthenticated == true
            && httpContext.User.IsInRole(Helpers.AppRoles.Supervisor);
    }
}
