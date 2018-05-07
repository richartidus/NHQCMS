using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Logging;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization.Collaboration
{
    /// <summary>
    /// Authorization attribute that requires a user to be in a specific <see cref="DocumentCollaboration"/>.
    /// </summary>
    public class RequireInCollaborationAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// The name of the property which holds the ID of the object to get the required <see cref="DocumentCollaboration"/> from.
        /// </summary>
        private readonly string _idProperty;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequireInCollaborationAttribute"/> class.
        /// </summary>
        /// <param name="idProperty">The name of the property which holds the ID of the object to get the required <see cref="DocumentCollaboration"/> from.</param>
        public RequireInCollaborationAttribute(string idProperty)
        {
            _idProperty = idProperty;
        }

        /// <summary>
        /// Adds collaboration check to the standard MVC authorization method.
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
                var revisionPermissionService = new RevisionPermissionService(collaboration.Revision, currentUser);
                if (revisionPermissionService.UserIsActiveCollaborator() == false)
                {
                    var errorAlert = new ErrorAlertView
                    {
                        Title = "Access Denied",
                        Message = "You are not a member of the requested collaboration."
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
