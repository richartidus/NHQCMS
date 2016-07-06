using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Logging;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorization attribute that requires a user's <see cref="Account"/> to have a permission within TDL CaT <see cref="Group"/>.
    /// </summary>
    public class RequireInTdlCatWithPermissionFilter : BaseAuthorizeAttribute
    {
        /// <summary>
        /// Logger for logging information.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The <see cref="Permission"/> the user's <see cref="Group"/> <see cref="Account"/> requires.
        /// </summary>
        private readonly Permission _requiredPermission;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequireInTdlCatWithPermissionFilter"/> class.
        /// </summary>
        /// <param name="logger">Logger to write messages to.</param>
        /// <param name="requiredPermission">The permission the users group account requires.</param>
        public RequireInTdlCatWithPermissionFilter(ILogger logger, Permission requiredPermission)
        {
            _logger = logger;
            _requiredPermission = requiredPermission;
        }

        /// <summary>
        /// Adds TDL CaT group check with permission to the standard MVC authorization method.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            // Services are injected here; injecting in constructor causes caching issue.
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();

            // Fetch the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            try
            {
                // Fetch the group.
                var tdlCatGroup = unitOfWork.GetRepository<Group>().GetTdlCat();

                // Fetch the account for the group.
                var account = tdlCatGroup.GetAccountForUser(currentUser);

                // Check the account has the required permission.
                var roleChecker = new PermissionChecker(
                    unitOfWork.GetRepository<GlobalPermission>(),
                    unitOfWork.GetRepository<AccountPermission>());
                roleChecker.RequirePermission(account, _requiredPermission);
            }
            catch (MissingPermissionException exception)
            {
                _logger.Fatal(exception.Message);
                filterContext.Result = GetAccessDeniedResult();
            }
            catch (GroupAccountNotFoundException exception)
            {
                _logger.Fatal(exception.Message);
                filterContext.Result = GetAccessDeniedResult();
            }
        }
    }
}
