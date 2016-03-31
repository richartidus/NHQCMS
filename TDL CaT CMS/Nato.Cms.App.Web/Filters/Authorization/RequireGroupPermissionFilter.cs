using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization.GroupResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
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
    /// Authorization attribute that requires a user to have a permission within a group.
    /// </summary>
    public class RequireGroupPermissionFilter : AuthorizeAttribute
    {
        /// <summary>
        /// The source object to resolve the group ID from.
        /// </summary>
        private readonly GroupIdSource m_groupIdSource;

        /// <summary>
        /// The name of the property which holds the ID to resolve the group from.
        /// </summary>
        private readonly string m_idProperty;

        /// <summary>
        /// Logger to write log messages to.
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// The permission the users group account requires.
        /// </summary>
        private readonly Permission m_requiredPermission;

        /// <summary>
        /// The ID value to resolve the group from.
        /// </summary>
        private int m_id;

        /// <summary>
        /// Requires a user's group account to have a permission.
        /// </summary>
        /// <param name="idProperty">The name of the property which holds the ID of the object to get the required group from.</param>
        /// <param name="groupIdSource">The source to resolve the group ID from.</param>
        /// <param name="requiredPermission">The permission the users group account requires.</param>
        public RequireGroupPermissionFilter(
            ILogger logger,
            string idProperty,
            GroupIdSource groupIdSource,
            Permission requiredPermission)
        {
            m_idProperty = idProperty;
            m_groupIdSource = groupIdSource;
            m_requiredPermission = requiredPermission;
            m_logger = logger;
        }

        /// <summary>
        /// Adds group permission check to the standard MVC authorization method.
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

            UpdateIdValue(filterContext);

            var groupResolverFactory = new GroupResolverFactory(unitOfWork);
            var groupResolver = groupResolverFactory.GetGroupSource(m_groupIdSource);

            try
            {
                var group = groupResolver.GetGroup(m_id);

                var account = group.GetAccountForUser(currentUser.CmsUser);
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
        /// Updates the ID property of the attribute if m_idProperty has been specified.
        /// </summary>
        /// <param name="context">The context to get the ID property from.</param>
        private void UpdateIdValue(ControllerContext context)
        {
            if (m_idProperty != null)
            {
                m_id = Convert.ToInt32(context.Controller.ValueProvider.GetValue(m_idProperty).AttemptedValue);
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
