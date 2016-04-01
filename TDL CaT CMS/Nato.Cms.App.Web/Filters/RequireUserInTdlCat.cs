using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization.GroupResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain.Enums;
using Ninject;
using Nato.Cms.Models.Domain.Extensions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Domain.Repositories.Extensions;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Authorization attribute that requires a user to be in a specific group.
    /// </summary>
    public class RequireUserInTdlCat : AuthorizeAttribute
    {
        /// <summary>
        /// The required role, if any.
        /// </summary>
        private readonly Role m_requiredRole;

        /// <summary>
        /// Requires a user to be in the passed group.
        /// </summary>
        /// <param name="groupId">The group ID of the group that is required.</param>
        /// <param name="groupIdSource">The source to resolve the group ID from.</param>
        /// <param name="requiredRole">The required role in the group (if any).</param>
        public RequireUserInTdlCat(Role requiredRole = Role.None)
        {
            m_requiredRole = requiredRole;
        }

        /// <summary>
        /// Adds group check to the standard MVC authorization method.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            // Services are injected here; injecting in constructor causes caching issue.
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            var groupResolverFactory = new GroupResolverFactory(unitOfWork);
            var groupResolver = new IdResolver(unitOfWork);

            try
            {
                var group = groupResolver.GetGroup(3);
                var userIsAuthorized = false;
                if (m_requiredRole == Role.None)
                {
                    userIsAuthorized = group.IsActiveInGroup(currentUser);
                }
                else
                {
                    userIsAuthorized = group.IsActiveInGroupWithRole(currentUser, m_requiredRole);
                }

                if (!userIsAuthorized)
                {
                    var errorAlert = new ErrorAlertView
                    {
                        Title = "Access Denied",
                        Message =
                            "You are not a member of the required group or do not have the required role to access this page."
                    };

                    filterContext.Result = errorAlert.ErrorViewResult;
                }
            }
            catch (EntityNotFoundException)
            {
                filterContext.Result = new HttpNotFoundResult();
            }
        }
    }
}
