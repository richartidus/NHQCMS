using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.GroupResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorization attribute that requires an <see cref="Account"/> to be in a specific <see cref="Group"/>.
    /// </summary>
    public class RequireInGroupAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// The name of the property which holds the ID to resolve the <see cref="Group"/> from.
        /// </summary>
        private readonly string _idProperty;

        /// <summary>
        /// The source object to resolve the <see cref="Group"/> ID from.
        /// </summary>
        private readonly ResolverIdSource _resolverIdSource;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequireInGroupAttribute"/> class.
        /// </summary>
        /// <param name="idProperty">The name of the property which holds the ID of the object to get the required <see cref="Group"/> from.</param>
        /// <param name="resolverIdSource">The source to resolve the <see cref="Group"/> ID from.</param>
        public RequireInGroupAttribute(string idProperty, ResolverIdSource resolverIdSource = ResolverIdSource.GroupId)
        {
            _idProperty = idProperty;
            _resolverIdSource = resolverIdSource;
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

            var user = (string)HttpContext.Current.Session["Username"];
            
            // Fetch the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(user);

            // Fetch the group resolver.
            var groupIdToResolve = FetchIdValue(filterContext, _idProperty);
            var groupResolverFactory = new GroupResolverFactory(unitOfWork);
            var groupResolver = groupResolverFactory.GetResolver(_resolverIdSource);

            try
            {
                // Fetch the group.
                var group = groupResolver.GetGroup(groupIdToResolve);

                // Is the user within the group?
                if (group.IsActive(currentUser) == false)
                {
                    filterContext.Result = GetAccessDeniedResult();
                }
            }
            catch (EntityNotFoundException)
            {
                filterContext.Result = new HttpNotFoundResult();
            }
        }
    }
}
