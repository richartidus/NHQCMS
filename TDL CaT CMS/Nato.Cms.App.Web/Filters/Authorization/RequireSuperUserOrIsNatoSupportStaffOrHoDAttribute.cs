using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorize attribute to require the current <see cref="User"/> to be either a super user or Nhqc3s staff.
    /// </summary>
    public class RequireSuperUserOrIsNatoSupportStaffOrHoDAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// Authorizes the <see cref="User"/> if they are either a super user or Nhqc3s staff.
        /// </summary>
        /// <param name="filterContext">The current context that the authorization is currently in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();

            // Fetches the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);
            // Checks if the user is either a super user or Nhqc3s Staff.
            if (currentUser == null ||
                (currentUser.SuperUser == false &&
                currentUser.IsNatoSupportStaff() == false && currentUser.IsHod(currentUser) == false))
            {
                filterContext.Result = GetAccessDeniedResult();
            }
        }
    }
}