using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Ninject;
using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Common.Logging;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Authorization attribute that requires a user to be within a specific collaboration.
    /// </summary>
    public class RequireUserInCollaborationFilter : AuthorizeAttribute
    {
        /// <summary>
        /// Reference to the property that holds the collaboration Id.
        /// </summary>
        private readonly string _idProperty;

        /// <summary>
        /// Logger for logging information.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The current user.
        /// </summary>
        private SystemUser _currentUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequireUserInCollaborationFilter"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="collaborationProperty">Reference to the property that holds the collaboration Id.</param>
        public RequireUserInCollaborationFilter(ILogger logger, string collaborationProperty)
        {
            _idProperty = collaborationProperty;
            _logger = logger;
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
            _currentUser = SystemUser.GetCurrentUser(
                kernel.Get<IMembershipService>(),
                kernel.Get<IProfileService>(),
                kernel.Get<UnitOfWork>());

            try
            {
                if (!UserIsAuthorised(filterContext, unitOfWork))
                {
                    var errorAlert = new ErrorAlertView
                    {
                        Title = "Access Denied",
                        Message =
                            "You are not a member of the required group or do not have the required role to access this page."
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
                var errorReference = _logger.LogUnhandledException(ex);
                var errorView = new ErrorAlertView
                {
                    Title = "Error",
                    Message = $"An error has occurred. Please contact your administrator. Error Reference {errorReference}"
                };
                filterContext.Result = errorView.ErrorViewResult;
            }
        }

        /// <summary>
        /// Return a boolean value indicating whether the user is authorized or not.
        /// </summary>
        /// <returns>Boolean value indicating whether the user is authorized or not.</returns>
        /// <param name="context">The context the authorization is running in.</param>
        /// <param name="unitOfWork">The unit of work that the </param>
        private bool UserIsAuthorised(AuthorizationContext context, UnitOfWork unitOfWork)
        {
            var id = Convert.ToInt32(context.Controller.ValueProvider.GetValue(_idProperty).AttemptedValue);
            var collaboration = unitOfWork.GetRepository<DocumentCollaboration>().Get(id);
            var isCollaborator = collaboration.Collaborators.Any(collaborator => collaborator.User.Id == _currentUser.CmsUser.Id);
            var isOriginator = collaboration.OriginatorUser.Id == _currentUser.CmsUser.Id;
            return isCollaborator || isOriginator;
        }
    }
}