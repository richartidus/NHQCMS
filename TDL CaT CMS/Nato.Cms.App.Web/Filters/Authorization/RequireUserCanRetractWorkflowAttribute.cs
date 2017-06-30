using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorization attribute that requires that a <see cref="User"/> can retract a <see cref="DgwmWorkflow"/>
    /// whilst reviewing a <see cref="Ac322Document"/>.
    /// </summary>
    public class RequireUserCanRetractWorkflowAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// The name of hte property which holds the ID to resolve the <see cref="DgwmWorkflow"/> from.
        /// </summary>
        private readonly string _workflowIdProperty;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequireUserCanRetractWorkflowAttribute"/> class.
        /// </summary>
        /// <param name="idProperty">The <see cref="DgwmWorkflow"/> identifier to use.</param>
        public RequireUserCanRetractWorkflowAttribute(string idProperty)
        {
            if (string.IsNullOrEmpty(idProperty))
            {
                throw new ArgumentException("Id Property name cannot be null.", nameof(idProperty));
            }

            _workflowIdProperty = idProperty;
        }

        /// <summary>
        /// Determine whether the current <see cref="User"/> has the permission to retract the requested <see cref="DgwmWorkflow"/>.
        /// </summary>
        /// <param name="filterContext">The action that is currently executing.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();

            // Get the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            // Fetch the workflow
            var workflowId = FetchIdValue(filterContext, _workflowIdProperty);
            var workflow = unitOfWork.GetRepository<DgwmWorkflow>().Get(workflowId);

            // Validate that the user can retract the workflow.
            CheckUserCanRetractWorkflow(filterContext, currentUser, workflow);
        }

        /// <summary>
        /// Determine that the provided <see cref="User"/> can retract the requested <see cref="DgwmWorkflow"/>.
        /// </summary>
        /// <param name="context">The action that is currently executing.</param>
        /// <param name="currentUser">The current <see cref="User"/> that is performing the request.</param>
        /// <param name="workflow">The <see cref="DgwmWorkflow"/> that is being requested for a retraction.</param>
        /// <remarks>
        /// If the <see cref="User"/> cannot retrect the <see cref="DgwmWorkflow"/>, then the returned
        /// result is an <see cref="ErrorAlertView"/>.
        /// </remarks>
        private void CheckUserCanRetractWorkflow(AuthorizationContext context, User currentUser, DgwmWorkflow workflow)
        {
            // Ensure user is able to perform a retraction.
            var previousReviewLine = workflow.GetReviewingReviewLine().GetPreviousExcludingNotRequired();
            if (previousReviewLine == null || previousReviewLine.Reviewer.Id != currentUser.Id)
            {
                var errorAlert = new ErrorAlertView
                {
                    Title = "Access Denied",
                    Message = "You cannot retract the review workflow of this document.",
                    Description = "Access has been restricted based on your account information."
                };

                context.Result = errorAlert.ErrorViewResult;
            }
        }
    }
}