using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorize attribute to require the current <see cref="User"/> to have a <see cref="User.Status"/> of
    /// <see cref="Statuses.NATO"/>.
    /// </summary>
    public class RequireNatoUserAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// Adds NATO user check to the standard MVC authorization method.
        /// </summary>
        /// <param name="filterContext">The current context that the authorization is currently running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            // Services are injected here; injecting in a constructor causes caching issue.
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();

            // Fetch the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            // Check the current user has the NATO status.
            if (currentUser == null || currentUser.Status != Statuses.NATO)
            {
                filterContext.Result = GetAccessDeniedResult(filterContext);
            }
        }
    }
}