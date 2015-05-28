using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization.GroupResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorization attribute that requires a user to be in a specific group.
    /// </summary>
    public class RequireUserInGroupFilter : AuthorizeAttribute
    {
        /// <summary>
        /// Unit of Work for database access.
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Membership service for ASP.NET membership.
        /// </summary>
        private readonly IMembershipService m_membershipService;

        /// <summary>
        /// Profile service for working with ASP.NET profiles.
        /// </summary>
        private readonly IProfileService m_profileService;

        /// <summary>
        /// The ID value to resolve the group from.
        /// </summary>
        private int m_id;

        /// <summary>
        /// The name of the property which holds the ID to resolve the group from.
        /// </summary>
        private readonly string m_idProperty;

        /// <summary>
        /// The source object to resolve the group ID from.
        /// </summary>
        private readonly GroupIdSource m_groupIdSource;

        /// <summary>
        /// The required role, if any.
        /// </summary>
        private readonly Account.Roles m_requiredRole;

        /// <summary>
        /// Requires a user to be in the passed group.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work for database access.</param>
        /// <param name="membershipService">Membership service for ASP.NET membership.</param>
        /// <param name="profileService">Profile service for working with ASP.NET profiles.</param>
        /// <param name="idProperty">The name of the property which holds the ID of the object to get the required group from.</param>
        /// <param name="groupIdSource">The source to resolve the group ID from.</param>
        /// <param name="requiredRole">The required role in the group (if any).</param>
        public RequireUserInGroupFilter(UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService,
            string idProperty, GroupIdSource groupIdSource, Account.Roles requiredRole)
        {
            m_idProperty = idProperty;
            m_groupIdSource = groupIdSource;
            m_requiredRole = requiredRole;
            m_unitOfWork = unitOfWork;
            m_membershipService = membershipService;
            m_profileService = profileService;
        }

        /// <summary>
        /// Requires a user to be in the passed group.
        /// </summary>
        /// <param name="groupId">The group ID of the group that is required.</param>
        /// <param name="groupIdSource">The source to resolve the group ID from.</param>
        /// <param name="requiredRole">The required role in the group (if any).</param>
        public RequireUserInGroupAttribute(int groupId, GroupIdSource groupIdSource = GroupIdSource.GroupId, Account.Roles requiredRole = Account.Roles.None)
        {
            m_id = groupId;
            m_groupIdSource = groupIdSource;
            m_requiredRole = requiredRole;
        }

        /// <summary>
        /// Adds group check to the standard MVC authorization method.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            var currentUser = SystemUser.GetCurrentUser(
                    m_membershipService, m_profileService, m_unitOfWork);

            UpdateIdValue(filterContext);

            var groupResolverFactory = new GroupResolverFactory(m_unitOfWork);
            var groupResolver = groupResolverFactory.GetGroupSource(m_groupIdSource);

            try
            {
                var group = groupResolver.GetGroup(m_id);
                var userIsAuthorized = false;
                if (m_requiredRole == Account.Roles.None)
                {
                    userIsAuthorized = currentUser.IsActiveInGroup(group);
                }
                else
                {
                    userIsAuthorized = currentUser.IsActiveInGroupWithRole(group, m_requiredRole);
                }

                if (!userIsAuthorized)
                {
                    var errorAlert = new ErrorAlertView
                    {
                        Title = "Access Denied",
                        Message = "You are not a member of the required group or do not have the required role to access this page."
                    };

                    filterContext.Result = errorAlert.ErrorViewResult;
                }
            }
            catch (EntityNotFoundException)
            {
                filterContext.Result = new HttpNotFoundResult();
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