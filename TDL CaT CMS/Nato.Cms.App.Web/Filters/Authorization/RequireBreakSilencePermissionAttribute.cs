using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.DocumentResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorize attribute to require the user to be able to break the silence.
    /// </summary>
    public class RequireBreakSilencePermissionAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// The name of the property which hold the Id to resolve the <see cref="ImsDocument"/> from.
        /// </summary>
        private readonly string _idProperty;

        /// <summary>
        /// The source object to resolve the <see cref="ImsDocument"/>s Id.
        /// </summary>
        private readonly ResolverIdSource _resolverIdSource;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequireBreakSilencePermissionAttribute"/> class.
        /// </summary>
        /// <param name="idProperty">The Id of the document to check.</param>
        /// <param name="resolverIdSource">The Id source resolver.</param>
        public RequireBreakSilencePermissionAttribute(string idProperty, ResolverIdSource resolverIdSource)
        {
            _idProperty = idProperty
                ?? throw new ArgumentNullException(nameof(idProperty), "Cannot be null.");
            _resolverIdSource = resolverIdSource;
        }

        /// <summary>
        /// Checks if the <see cref="User"/> has the permission to break the silence on the document.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            // Services are injected here; injecting in the constructor causes caching issue.
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();
            var permissionService = kernel.Get<ImsDocumentPermissionService>();

            // Fetch the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            // Fetch the docuemnt resolver.
            var documentIdToResolve = FetchIdValue(filterContext, _idProperty);
            var documentResolver = new ImsDocumentResolver(unitOfWork);
            var document = documentResolver.GetImsDocument(documentIdToResolve);

            // Checks if user has permission to break the silence on the document.
            bool authorized = permissionService.CanBreakSilence(document, currentUser);

            if (authorized == false)
            {
                filterContext.Result = GetAccessDeniedPartialResult();
            }

        }
    }
}