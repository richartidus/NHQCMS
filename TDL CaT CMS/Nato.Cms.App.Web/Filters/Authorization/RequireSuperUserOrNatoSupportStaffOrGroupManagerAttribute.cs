using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    public class RequireSuperUserOrNatoSupportStaffOrGroupManagerAttribute : BaseAuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();

            // Get the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            var isGroupManager = currentUser.Accounts.Any(a => a.AccountPermissionRole() == PermissionRole.GroupManager);

            // Check if the user is either superuser, support staff or a group manager.
            if (currentUser == null)
            {
                filterContext.Result = GetAccessDeniedResult();
            }

            if (!currentUser.SuperUser && !currentUser.IsNatoSupportStaff() && !isGroupManager)
            {
                filterContext.Result = GetAccessDeniedResult();
            }
        }

    }
}