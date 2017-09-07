using Hangfire.Annotations;
using Hangfire.Dashboard;
using Microsoft.Owin;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Filter to allow only super users to access the Hangfire dashboard.
    /// </summary>
    public class RequireSuperUserHangfireFilter : IDashboardAuthorizationFilter
    {
        /// <summary>
        /// Check the user can access the dashboard.
        /// </summary>
        /// <param name="context">Context the authorization is running within.</param>
        /// <returns>True if authorized, false otherwise.</returns>
        public bool Authorize([NotNull] DashboardContext context)
        {
            // Services are injected here; injecting in constructor causes caching issue.
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();

            // Fetch the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(new OwinContext(context.GetOwinEnvironment()).Authentication.User.Identity.Name);

            // Check the current user has SuperUser privileges.
            return currentUser != null && currentUser.SuperUser;
        }
    }
}