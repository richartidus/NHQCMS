using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.GroupResolver;
using Nato.Cms.App.Web.Filters.UserResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorize attribute to require the current user to have Super User permission.
    /// </summary>
    public class RequireCurrentOrSuperUserAttribute : BaseAuthorizeAttribute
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
        /// Initializes a new instance of the <see cref="RequireCurrentOrSuperUserAttribute"/> class.
        /// </summary>
        /// <param name="idProperty">
        /// The name of the property which holds the ID of the object to get the required <see cref="User"/> from.
        /// </param>
        /// <param name="resolverIdSource">The source to resolve the <see cref="User"/> ID from.</param>
        public RequireCurrentOrSuperUserAttribute(string idProperty, ResolverIdSource resolverIdSource)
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

            // Fetch the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            // Fetch the user resolver.
            var userIdToResolve = FetchIdValue(filterContext, _idProperty);
            var userResolverFactory = new UserResolverFactory(unitOfWork);
            var userResolver = userResolverFactory.GetResolver(_resolverIdSource);

            // Fetch the user.
            var targetUser = userResolver.GetUser(userIdToResolve);

            // Check if current and target user is the same, or if the current user is a super user.
            if (currentUser.Id != targetUser.Id
                && currentUser.SuperUser == false)
            {
                filterContext.Result = GetAccessDeniedResult();
            }
        }
    }
}
