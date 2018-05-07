using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Logging;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization.Collaboration
{
    /// <summary>
    /// Authorization attribute that requires a <see cref="DocumentCollaboration"/> has a certain <see cref="DocumentCollaboration.Status"/>.
    /// </summary>
    public class RequireCollaborationWithStatusAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// The name of the property which holds the ID of the object to get the required <see cref="DocumentCollaboration"/> for.
        /// </summary>
        private readonly string _idProperty;

        /// <summary>
        /// The status that the <see cref="DocumentCollaboration"/> is required to be.
        /// </summary>
        private readonly DocumentCollaborationStatus _status;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequireCollaborationWithStatusAttribute"/> class.
        /// </summary>
        /// <param name="idProperty">
        /// The name of the property which holds the ID of the object to retrieve the required
        /// <see cref="DocumentCollaboration"/> with.
        /// </param>
        /// <param name="status">The status that the <see cref="DocumentCollaboration"/> is required to be.</param>
        public RequireCollaborationWithStatusAttribute(string idProperty, DocumentCollaborationStatus status)
        {
            _idProperty = idProperty;
            _status = status;
        }

        /// <summary>
        /// Adds the <see cref="DocumentCollaboration"/> status check to the standard MV authorization method.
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

            // Fetch the collaboration to resolve.
            var collaborationIdToResolve = FetchIdValue(filterContext, _idProperty);

            try
            {
                // Fetch the collaboration and determine whether the current user is involved.
                var collaboration = unitOfWork.GetRepository<DocumentCollaboration>().Get(collaborationIdToResolve);
                if (collaboration.Status != _status)
                {
                    var errorAlert = new ErrorAlertView
                    {
                        Title = "Invalid Collaboration Status",
                        Message = "Requested Collaboration is not in a valid state."
                    };

                    filterContext.Result = errorAlert.ErrorViewResult;
                }
            }
            catch (EntityNotFoundException)
            {
                filterContext.Result = new HttpNotFoundResult();
            }
            catch (Exception ex)
            {
                var errorReference = logger.LogUnhandledException(ex);
                var errorView = new ErrorAlertView
                {
                    Title = "Error",
                    Message = $"An error has occurred. Please contact your administrator. Error Reference {errorReference}"
                };

                filterContext.Result = errorView.ErrorViewResult;
            }
        }
    }
}