using System.ComponentModel.DataAnnotations;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single <see cref="DgwmWorkflow"/> where the <see cref="User"/> being deleted is the <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
    /// </summary>
    public class DeleteUserDocumentReviewerItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentReviewerItemViewModel"/> class.
        /// </summary>
        /// <param name="reviewLine">The <see cref="DgwmWorkflowReviewLine"/> to initialize the <see cref="DeleteUserDocumentReviewerItemViewModel"/> with.</param>
        public DeleteUserDocumentReviewerItemViewModel(DgwmWorkflowReviewLine reviewLine)
        {
            reviewLine.EnsureNotNull(nameof(reviewLine));

            ReviewLineId = reviewLine.Id;
            UserId = reviewLine.Reviewer.Id;
            DocumentId = reviewLine.Workflow.Document.Id;
            DocumentNumber = reviewLine.Workflow.Document.DocumentNumber;
            ReviewerName = reviewLine.Reviewer.DisplayName;
            ReviewerType = EnumHelper.GetValueDisplayName<DgwmReviewerType>(reviewLine.ReviewerType);
            ReviewState = EnumHelper.GetValueDisplayName<DgwmWorkflowReviewLineState>(reviewLine.ReviewLineState);
            ReviewerOrder = reviewLine.Order.ToString();
        }

        /// <summary>
        /// Gets the Id of the <see cref="DgwmWorkflowReviewLine"/>.
        /// </summary>
        [Required]
        public int? ReviewLineId { get; private set; }

        /// <summary>
        /// Gets the Id of the <see cref="User"/> being deleted.
        /// </summary>
        [Required]
        public int? UserId { get; private set; }

        /// <summary>
        /// Gets the Id of the <see cref="ImsDocument"/> that is under review.
        /// </summary>
        [Required]
        public int? DocumentId { get; private set; }

        /// <summary>
        /// Gets the <see cref="Document.DocumentNumber"/>.
        /// </summary>
        public string DocumentNumber { get; private set; }

        /// <summary>
        /// Gets the name of the <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// </summary>
        public string ReviewerName { get; private set; }

        /// <summary>
        /// Gets the <see cref="DgwmWorkflowReviewLine.ReviewerType"/>.
        /// </summary>
        public string ReviewerType { get; private set; }

        /// <summary>
        /// Gets the state of the <see cref="DgwmWorkflowReviewLine"/>.
        /// </summary>
        public string ReviewState { get; private set; }

        /// <summary>
        /// Gets the <see cref="DgwmWorkflowReviewLine.Order"/>.
        /// </summary>
        public string ReviewerOrder { get; private set; }
    }
}