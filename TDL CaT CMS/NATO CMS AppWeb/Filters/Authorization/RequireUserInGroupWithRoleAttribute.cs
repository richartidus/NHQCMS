using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization.GroupResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorization attribute that requires a user to be in a specific group.
    /// </summary>
    public class RequireUserInGroupWithRoleAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// The ID value to resolve the group from.
        /// </summary>
        private int m_id;

        /// <summary>
        /// The name of the property which holds the ID to resolve the group from.
        /// </summary>
        private readonly string m_idProperty;

        /// <summary>
        /// Unit of Work to use for database access.
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// The user being authorized.
        /// </summary>
        private readonly SystemUser m_currentUser;

        /// <summary>
        /// The source object to resolve the group ID from.
        /// </summary>
        private readonly GroupIdSource m_groupIdSource;

        private readonly Account.Roles m_requiredRole;

        /// <summary>
        /// Requires a user to be in a specific group.
        /// </summary>
        /// <param name="id">The database ID of the group the user must belong to.</param>
        public RequireUserInGroupWithRoleAttribute(int id, Account.Roles requiredRole)
        {
            m_id = id;
            m_groupIdSource = GroupIdSource.GroupId;
            m_requiredRole = requiredRole;
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            m_unitOfWork = kernel.Get<UnitOfWork>();
            m_currentUser = SystemUser.GetCurrentUser(
                    kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), kernel.Get<UnitOfWork>());
        }

        /// <summary>
        /// Requires a user to be in the passed group.
        /// </summary>
        /// <param name="idProperty">The name of the property which holds the ID of the object to get the required group from.</param>
        /// <param name="groupIdSource">The source to resolve the group ID from.</param>
        public RequireUserInGroupWithRoleAttribute(string idProperty, Account.Roles requiredRole, GroupIdSource groupIdSource = GroupIdSource.GroupId)
        {
            m_idProperty = idProperty;
            m_groupIdSource = groupIdSource;
            m_requiredRole = requiredRole;
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            m_unitOfWork = kernel.Get<UnitOfWork>();
            m_currentUser = SystemUser.GetCurrentUser(
                    kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), kernel.Get<UnitOfWork>());
        }

        /// <summary>
        /// Adds group check to the standard MVC authorization method.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            UpdateIdValue(filterContext);

            var groupResolverFactory = new GroupResolverFactory(m_unitOfWork);
            var groupResolver = groupResolverFactory.GetGroupSource(m_groupIdSource);
            var group = groupResolver.GetGroup(m_id);
            
            if (!m_currentUser.IsActiveInGroupWithRole(group, m_requiredRole))
            {
                var errorAlert = new ErrorAlertView
                {
                    Title = "Access Denied",
                    Message = "You are not a member of the required group."
                };

                filterContext.Result = errorAlert.ErrorViewResult;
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
    }
}