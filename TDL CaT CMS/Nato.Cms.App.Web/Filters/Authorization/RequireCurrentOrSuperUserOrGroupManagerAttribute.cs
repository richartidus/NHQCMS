using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.UserResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Models.Enums;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    public class RequireCurrentOrSuperUserOrGroupManagerAttribute : BaseAuthorizeAttribute
    {
        private readonly string _idProperty;
        private readonly ResolverIdSource _resolverIdSource;

        public RequireCurrentOrSuperUserOrGroupManagerAttribute(string idProperty, ResolverIdSource resolverIdSource)
        {
            _idProperty = idProperty;
            _resolverIdSource = resolverIdSource;
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();

            var currentUser = unitOfWork.GetRepository<User>().GetByUsername(filterContext.HttpContext.User.Identity.Name);

            var userIdToResolve = FetchIdValue(filterContext, _idProperty);
            var userResolverFactory = new UserResolverFactory(unitOfWork);
            var userResolver = userResolverFactory.GetResolver(_resolverIdSource);

            var targetUser = userResolver.GetUser(userIdToResolve);

            var isGroupManager = currentUser.Accounts.Any(a => a.AccountPermissionRole() == PermissionRole.GroupManager);

            if(currentUser.Id != targetUser.Id &&
               !currentUser.SuperUser &&
               !isGroupManager)
            {
                filterContext.Result = GetAccessDeniedResult();
            }
        }
    }
}