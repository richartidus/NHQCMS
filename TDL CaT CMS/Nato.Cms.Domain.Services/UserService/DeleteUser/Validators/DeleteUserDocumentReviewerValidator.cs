using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Services.DGWM.Interfaces;

using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Validator to ensure that the given <see cref="User"/> is not a current <see cref="DgwmWorkflowReviewLine.Reviewer"/> of any <see cref="Document"/>s.
    /// </summary>
    public class DeleteUserDocumentReviewerValidator : BaseDeleteUserValidator, IDeleteUserValidator, IDeleteUserDocumentReviewerValidator
    {
        /// <summary>
        /// Service for interacting with <see cref="DgwmWorkflow"/> entities.
        /// </summary>
        private readonly IDgwmWorkflowService _reviewWorkflowService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentReviewerValidator"/> class.
        /// </summary>
        /// <param name="dgwmWorkflowService">Service for interacting with <see cref="DgwmWorkflow"/> entities.</param>
        public DeleteUserDocumentReviewerValidator(
            IDgwmWorkflowService dgwmWorkflowService)
        {
            _reviewWorkflowService = dgwmWorkflowService
                ?? throw new ArgumentNullException(nameof(dgwmWorkflowService), "Cannot be null");
        }

        /// <summary>
        /// Method to check if the given <see cref="User"/> is a <see cref="DgwmWorkflowReviewLine.Reviewer"/> of any <see cref="Document"/>s.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is not a <see cref="DgwmWorkflowReviewLine.Reviewer"/> of any <see cref="Document"/>s.</returns>
        public override bool CanBeDeleted(User user)
        {
            var currentReviewerLines = _reviewWorkflowService.GetCurrentReviewerLines(user);
            return currentReviewerLines.Count() == 0 || currentReviewerLines == null;
        }
    }
}
