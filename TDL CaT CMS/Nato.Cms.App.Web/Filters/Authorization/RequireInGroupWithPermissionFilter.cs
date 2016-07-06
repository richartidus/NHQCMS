using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.GroupResolver;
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
    /// Authorization attribute that requires an <see cref="Account"/> to have a <see cref="Permission"/> within a <see cref="Group"/>.
    /// </summary>
    public class RequireInGroupWithPermissionFilter : BaseAuthorizeAttribute
    {
        /// <summary>
        /// Logger for logging information.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The name of the property which holds the ID to resolve the <see cref="Group"/> from.
        /// </summary>
        private readonly string _idProperty;

        /// <summary>
        /// The source object to resolve the <see cref="Group"/> ID from.
        /// </summary>
        private readonly GroupIdSource _groupIdSource;

        /// <summary>
        /// The <see cref="Permission"/> the user's <see cref="Group"/> <see cref="Account"/> requires.
        /// </summary>
        private readonly Permission _requiredPermission;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequireInGroupWithPermissionFilter"/> class.
        /// </summary>
        /// <param name="logger">Logger to write messages to.</param>
        /// <param name="idProperty">The name of the property which holds the ID of the object to get the required <see cref="Group"/> from.</param>
        /// <param name="groupIdSource">The source to resolve the <see cref="Group"/> ID from.</param>
        /// <param name="requiredPermission">The <see cref="Permission"/> the user's <see cref="Group"/> <see cref="Account"/> requires.</param>
        public RequireInGroupWithPermissionFilter(ILogger logger, string idProperty, GroupIdSource groupIdSource, Permission requiredPermission)
        {
            _logger = logger;
            _idProperty = idProperty;
            _groupIdSource = groupIdSource;
            _requiredPermission = requiredPermission;
        }

        /// <summary>
        /// Adds group check with permission to the standard MVC authorization method.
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

            // Fetch the group resolver.
            var groupIdToResolve = FetchIdValue(filterContext, _idProperty);
            var groupResolverFactory = new GroupResolverFactory(unitOfWork);
            var groupResolver = groupResolverFactory.GetGroupSource(_groupIdSource);

            try
            {
                // Fetch the group.
                var group = groupResolver.GetGroup(groupIdToResolve);

                // Fetch the account for the group.
                var account = group.GetAccountForUser(currentUser);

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
