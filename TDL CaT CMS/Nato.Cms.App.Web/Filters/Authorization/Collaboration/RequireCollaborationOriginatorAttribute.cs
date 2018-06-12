using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Logging;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization.Collaboration
{
    /// <summary>
    /// Authorization attribute that requires a <see cref="User"/> is the originator of a specific <see cref="DocumentCollaboration"/>.
    /// </summary>
    public class RequireCollaborationOriginatorAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// The name of the property which holds the ID of the object to get the required <see cref="DocumentCollaboration"/> from.
        /// </summary>
        private readonly string _idProperty;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequireCollaborationOriginatorAttribute"/> class.
        /// </summary>
        /// <param name="idProperty">The name of the property which holds the ID of the object to get the required <see cref="DocumentCollaboration"/> from.</param>
        public RequireCollaborationOriginatorAttribute(string idProperty)
        {
            _idProperty = idProperty;
        }

        /// <summary>
        /// Adds originator collaboration check to the standard MVC authorization method.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            // Services are injected here; injecting in constructor causes caching issue.
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();
            var logger = kernel.Get<ILogger>();
            var mailSender = kernel.Get<ICollaborationMailSender>();
            var accountService = kernel.Get<IAccountService>();

            // Fetch the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            // Fetch the collaboration to resolve.
            var collaborationIdToResolve = FetchIdValue(filterContext, _idProperty);

            try
            {
                // Fetch the collaboration and determine whether the current user is involved.
                var collaboration = unitOfWork.GetRepository<DocumentCollaboration>().Get(collaborationIdToResolve);
                var collaborationService = new DocumentCollaborationService(unitOfWork, mailSender, logger, accountService);
                if (collaborationService.IsOriginator(collaboration, currentUser) == false)
                {
                    var errorAlert = new ErrorAlertView
                    {
                        Title = "Access Denied",
                        Message = "You are not the originator of the requested collaboration."
                    };

                    filterContext.Result = errorAlert.ErrorViewResult;
                }
            }
            catch (EntityNotFoundException)
            {
                // Entity was not found, return 404.
                filterContext.Result = new HttpNotFoundResult();
            }
            catch (Exception ex)
            {
                // Generic exception thrown. Log and show error reference.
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