using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using Ninject;
using Nato.Cms.Models.Domain.Extensions;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorization attribute that requires a user to have a permission within TDL CaT.
    /// </summary>
    public class RequireTdlCatPermissionFilter : AuthorizeAttribute
    {
        /// <summary>
        /// Logger to write log messages to.
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// The permission the users group account requires.
        /// </summary>
        private readonly Permission m_requiredPermission;

        /// <summary>
        /// Requires a user's TDL CaT account to have a permission.
        /// </summary>
        /// <param name="logger">Logger to write messages to.</param>
        /// <param name="requiredPermission">The permission the users group account requires.</param>
        public RequireTdlCatPermissionFilter(ILogger logger, Permission requiredPermission)
        {
            m_requiredPermission = requiredPermission;
            m_logger = logger;
        }

        /// <summary>
        /// Adds permission check to the standard MVC authorization method.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            // Services are injected here; injecting in constructor causes caching issue.
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();

            var currentUser = SystemUser.GetCurrentUser(
                kernel.Get<IMembershipService>(),
                kernel.Get<IProfileService>(),
                kernel.Get<UnitOfWork>());

            try
            {
                var tdlCatGroup = unitOfWork.GetRepository<Group>().GetTdlCat();

                var account = tdlCatGroup.GetAccountForUser(currentUser.CmsUser);
                var roleChecker = new PermissionChecker(
                    unitOfWork.GetRepository<GlobalPermission>(),
                    unitOfWork.GetRepository<AccountPermission>());
                roleChecker.RequirePermission(account, m_requiredPermission);
            }
            catch (MissingPermissionException exception)
            {
                m_logger.Fatal(exception.Message);
                filterContext.Result = GetAccessDeniedResult();
            }
            catch (GroupAccountNotFoundException exception)
            {
                m_logger.Fatal(exception.Message);
                filterContext.Result = GetAccessDeniedResult();
            }
        }

        /// <summary>
        /// Gets a view informing the user that access is denied.
        /// </summary>
        /// <returns>Result containing error message that user does not have permission.</returns>
        private static ActionResult GetAccessDeniedResult()
        {
            var errorAlert = new ErrorAlertView
            {
                Title = "Access Denied",
                Message = "You do not have the required permission(s) to view this page."
            };

            return errorAlert.ErrorViewResult;
        }
    }
}
