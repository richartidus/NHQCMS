using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.DocumentResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorize attribute to require the current user to be an action officer for the given dcoument.
    /// </summary>
    public class RequireActionOfficerAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// The name of the property which hold the Id to resolve the <see cref="User"/> from.
        /// </summary>
        private readonly string _idProperty;

        /// <summary>
        /// The source object to resolve the <see cref="User"/> Id.
        /// </summary>
        private readonly ResolverIdSource _resolverIdSource;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequireActionOfficerAttribute"/> class.
        /// </summary>
        /// <param name="idProperty">The Id of the document to check.</param>
        /// <param name="resolverIdSource">The Id source resolver.</param>
        public RequireActionOfficerAttribute(string idProperty, ResolverIdSource resolverIdSource)
        {
            _idProperty = idProperty
                ?? throw new ArgumentNullException(nameof(idProperty), "Cannot be null.");
            _resolverIdSource = resolverIdSource;
        }

        /// <summary>
        /// Adds the action officer check to the standard MVC authorization method.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            // Services are injected here; injecting in the constructor causes caching issue.
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();

            // Fetch the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            // Fetch the Document resolver.
            var documentIdToResolve = FetchIdValue(filterContext, _idProperty);
            var documentResolver = new ImsDocumentResolver(unitOfWork);
            var document = documentResolver.GetImsDocument(documentIdToResolve);

            bool authorized = false;

            // Checks if user is action officer.
            foreach (var actionOfficer in document.ActionOfficers)
            {
                if (currentUser.Id == actionOfficer.Id)
                {
                    authorized = true;
                }
            }

            if (authorized == false)
            {
                filterContext.Result = GetAccessDeniedResult();
            }
        }
    }
}