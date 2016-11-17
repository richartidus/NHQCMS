using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using Nato.Cms.App.Web.Filters.GroupResolver;
using Nato.Cms.App.Web.Filters.UserResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.PermissionService;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorize attribute to require the current user to have Super User permission.
    /// </summary>
    public class RequireCurrentOrSuperUserOrGroupManagePermissionAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// The name of the property which holds the ID to resolve the <see cref="User"/> from.
        /// </summary>
        private readonly string _idProperty;

        /// <summary>
        /// The source object to resolve the <see cref="User"/> ID from.
        /// </summary>
        private readonly ResolverIdSource _resolverIdSource;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequireCurrentOrSuperUserOrGroupManagePermissionAttribute"/> class.
        /// </summary>
        /// <param name="idProperty">
        /// The name of the property which holds the ID of the object to get the required <see cref="User"/> from.
        /// </param>
        /// <param name="resolverIdSource">The source to resolve the <see cref="User"/> ID from.</param>
        public RequireCurrentOrSuperUserOrGroupManagePermissionAttribute(string idProperty, ResolverIdSource resolverIdSource)
        {
            _idProperty = idProperty;
            _resolverIdSource = resolverIdSource;
        }

        /// <summary>
        /// Adds current or super user check to the standard MVC authorization method.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            // Services are injected here; injecting in constructor causes caching issue.
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();
            var roleChecker = new PermissionChecker(
                unitOfWork.GetRepository<GlobalPermission>(),
                unitOfWork.GetRepository<AccountPermission>());

            // Fetch the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            // Fetch the entity ID to resolve from.
            var entityIdToResolve = FetchIdValue(filterContext, _idProperty);

            // Fetch the resolvers.
            var userResolverFactory = new UserResolverFactory(unitOfWork);
            var userResolver = userResolverFactory.GetResolver(_resolverIdSource);
            var groupResolverFactory = new GroupResolverFactory(unitOfWork);
            var groupResolver = groupResolverFactory.GetResolver(_resolverIdSource);

            // Fetch the target user and group.
            var targetUser = userResolver.GetUser(entityIdToResolve);

            var hasPermission = false;
            if (currentUser.Id == targetUser.Id)
            {
                hasPermission = true;
            }
            else if (currentUser.SuperUser)
            {
                hasPermission = true;
            }
            else
            {
                var targetGroup = groupResolver.GetGroup(entityIdToResolve);

                var account = targetGroup.GetAccount(currentUser);
                hasPermission = roleChecker.HasPermission(account, Permission.GroupsManage);
            }

            // Check if current and target user is the same, or if the current user is a super user.
            if (hasPermission == false)
            {
                filterContext.Result = GetAccessDeniedResult(filterContext);
            }
        }
    }
}
