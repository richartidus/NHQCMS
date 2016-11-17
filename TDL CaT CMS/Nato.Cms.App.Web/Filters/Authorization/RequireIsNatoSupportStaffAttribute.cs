using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorize attribute to require the current user to be associated to the NATO Support Staff.
    /// </summary>
    public class RequireIsNatoSupportStaffAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// Adds NATO Support Staff check to the standard MVC authorization method.
        /// </summary>
        /// <param name="filterContext">The current context that the authorization is currently running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            // Services are injected here; injecting in constructor causes caching issue.
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();

            // Fetch the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            // Check the current user is associated to the NATO Support Staff.
            if (currentUser == null || currentUser.IsNatoSupportStaff() == false)
            {
                filterContext.Result = GetAccessDeniedResult(filterContext);
            }
        }
    }
}