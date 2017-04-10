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
        /// Initializes a new instance of the <see cref="RetractReviewViewModel"/> class.
        /// </summary>
        /// <param name="reviewLineToRetractFrom"><see cref="DgwmWorkflowReviewLine"/> to retract from.</param>
        public RetractReviewViewModel(DgwmWorkflowReviewLine reviewLineToRetractFrom)
        {
            if (reviewLineToRetractFrom == null)
            {
                throw new ArgumentNullException(nameof(reviewLineToRetractFrom));
            }

            ReviewLineToRetractId = reviewLineToRetractFrom.Id;
            CurrentReviewerPosition = EnumHelper.GetValueDisplayName<DgwmReviewerType>(reviewLineToRetractFrom.ReviewerType);

            if (reviewLineToRetractFrom.ReviewerType == DgwmReviewerType.IHubPublishing)
            {
                // iHub publishing does not have a specific reviewer.
                // Use the word reviewers instead to show there are multiple possible reviewers.
                CurrentReviewerName = "reviewers";
            }
            else
            {
                CurrentReviewerName = reviewLineToRetractFrom.Reviewer.DisplayName;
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
        /// Gets or sets the ID of the <see cref="DgwmWorkflowReviewLine"/> to retract from.
        /// </summary>
        public int ReviewLineToRetractId { get; set; }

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