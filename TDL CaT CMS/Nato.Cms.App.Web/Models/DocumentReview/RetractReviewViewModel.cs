using System;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.DocumentReview
{
    /// <summary>
    /// View model to use when retracting a review within a <see cref="DgwmWorkflow"/>.
    /// </summary>
    public class RetractReviewViewModel
    {
        /// <summary>
        /// The value used when multiple reviewers are currently reviewing the document.
        /// </summary>
        private const string ReviewersDefaultValue = "reviewers";

        /// <summary>
        /// Initializes a new instance of the <see cref="RetractReviewViewModel"/> class.
        /// </summary>
        /// <param name="workflowToRetractIn"><see cref="DgwmWorkflow"/> to retract within.</param>
        public RetractReviewViewModel(DgwmWorkflow workflowToRetractIn)
        {
            if (workflowToRetractIn == null)
            {
                throw new ArgumentNullException(nameof(workflowToRetractIn));
            }

            WorkflowToRetractInId = workflowToRetractIn.Id;

            var currentReviewer = workflowToRetractIn.GetReviewingReviewLine();
            CurrentReviewerPosition = EnumHelper.GetValueDisplayName<DgwmReviewerType>(currentReviewer.ReviewerType);

            if (currentReviewer.ReviewerType == DgwmReviewerType.IHubPublishing)
            {
                // iHub publishing does not have a specific reviewer.
                // Use the word reviewers instead to show there are multiple possible reviewers.
                CurrentReviewerName = ReviewersDefaultValue;
            }
            else
            {
                CurrentReviewerName = currentReviewer.Reviewer.DisplayName;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RetractReviewViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC binding.</remarks>
        public RetractReviewViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the ID of the <see cref="DgwmWorkflow"/> to retract within.
        /// </summary>
        public int WorkflowToRetractInId { get; set; }

        /// <summary>
        /// Gets the position of the current reviewer within the workflow.
        /// </summary>
        public string CurrentReviewerPosition { get; }

        /// <summary>
        /// Gets the name of the current reviewer.
        /// </summary>
        public string CurrentReviewerName { get; }
    }
}