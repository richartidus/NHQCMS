using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Services.DGWM.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Validator to see if the given <see cref="User"/> is a reviewer of any <see cref="Document"/>s.
    /// </summary>
    public class DeleteUserDocumentReviewerValidator : BaseDeleteUserValidator, IDeleteUserValidator, IDeleteUserDocumentReviewerValidator
    {
        /// <summary>
        /// Service for interacting with <see cref="DgwmWorkflow"/> entities.
        /// </summary>
        private readonly IDgwmWorkflowReviewLineService _workflowReviewLineService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentReviewerValidator"/> class.
        /// </summary>
        /// <param name="workflowReviewLineService">Service for interaction with <see cref="DgwmWorkflow"/> entities.</param>
        public DeleteUserDocumentReviewerValidator(
            IDgwmWorkflowReviewLineService workflowReviewLineService)
        {
            _workflowReviewLineService = workflowReviewLineService
                ?? throw new ArgumentNullException(nameof(workflowReviewLineService), "Cannot be null");
        }

        /// <summary>
        /// Method to check and see if the given <see cref="User"/> is a reviewer of any <see cref="Document"/>s.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is not a reviewer of any <see cref="Document"/>s.</returns>
        public override bool CanBeDeleted(User user)
        {
            var currentReviewerLines = _workflowReviewLineService
                .GetDgwmWorkflowReviewLinesForReviewer(user)
                .Only(DgwmWorkflowReviewLineState.Reviewing);
            return currentReviewerLines == null ||
                currentReviewerLines.Any() == false;
        }
    }
}
