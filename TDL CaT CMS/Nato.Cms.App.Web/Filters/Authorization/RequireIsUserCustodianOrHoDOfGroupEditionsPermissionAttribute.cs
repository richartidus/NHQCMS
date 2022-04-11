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
    public class RequireIsUserCustodianOrHoDOfGroupEditionsPermissionAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// The <see cref="Permission"/> the user's <see cref="Group"/> <see cref="Account"/> requires.
        /// </summary>
        private readonly Permission _requiredPermission;

        /// <summary>
        /// The name of the property which holds the ID to resolve the <see cref="Group"/> from.
        /// </summary>
        private readonly string _idProperty;

        /// <summary>
        /// The source object to resolve the <see cref="Group"/> ID from.
        /// </summary>
        private readonly ResolverIdSource _resolverIdSource;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequireIsUserHodOfGroupCanEditEditionPermissionAttribute"/> class.
        /// </summary>
        /// <param name="idProperty">The name of the property which holds the ID of the object to get the required <see cref="ConfigurationItemEdition"/> from.</param>
        /// <param name="resolverIdSource">The source to resolve the <see cref="ConfigurationItemEdition"/> ID from.</param>
        /// <param name="requiredPermission">The <see cref="Permission"/> the user's <see cref="ConfigurationItemEdition"/> <see cref="Account"/> requires.</param>
        public RequireIsUserCustodianOrHoDOfGroupEditionsPermissionAttribute(Permission requiredPermission, string idProperty, ResolverIdSource resolverIdSource = ResolverIdSource.ConfigurationItemId)
        {
            _requiredPermission = requiredPermission;
            _idProperty = idProperty;
            _resolverIdSource = resolverIdSource;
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
            var logger = kernel.Get<ILogger>();

            // Fetch the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            // Fetch the group resolver.
            var configurationItemEditionIdToResolve = FetchIdValue(filterContext, _idProperty);
            var configurationItemEditionResolver = new ConfigurationItemEditionResolver(unitOfWork);

            try
            {
                // Fetch the group.
                var group = configurationItemEditionResolver.GetGroup(configurationItemEditionIdToResolve);

                var configurationItemEdition = unitOfWork.GetRepository<ConfigurationItemEdition>().Get(configurationItemEditionIdToResolve);

                // Fetch the account for the group.
                var account = group.GetAccount(currentUser);

                bool IsHoD = false;
                bool IsCustodianOfCI = false;

                if (!(currentUser.SuperUser || currentUser.IsDLSS()))
                {
                    if (!(currentUser.Id == account.UserId && account.Role.ToString() == Permission.HeadOfDelegation.ToString()))
                    {
                        IsHoD = true;
                    }

                    if (configurationItemEdition.ConfigurationItem.Custodian != null)
                    {
                        // Check the user is a custodian.
                        var isCustodian = configurationItemEdition.ConfigurationItem.Custodian.Id == currentUser.Id;

                        if (!isCustodian)
                        {
                            IsCustodianOfCI = true;
                        }
                    }

                    if (IsHoD == true && IsCustodianOfCI == true)
                    {
                        filterContext.Result = GetAccessDeniedResult();
                    }
                }
            }
            catch (InvalidHodException exception)
            {
                logger.Fatal(exception.Message);
                filterContext.Result = GetAccessDeniedResult();
            }
        }
    }
}