using System;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.DGWMWorkflow
{
    /// <summary>
    /// Model for storing the previous review action in a workflow process.
    /// </summary>
    public class DgwmWorkflowPreviousReviewAction : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DgwmWorkflowPreviousReviewAction"/> class.
        /// </summary>
        /// <param name="reviewLine">The review line to build the model with.</param>
        public DgwmWorkflowPreviousReviewAction(DgwmWorkflowReviewLine reviewLine)
            : base(reviewLine.Workflow.Id)
        {
            if (reviewLine == null)
            {
                throw new ArgumentNullException(nameof(reviewLine), "Cannot be null.");
            }

            Reviewer = reviewLine.Reviewer;
            Workflow = reviewLine.Workflow;
            ReviewAction = reviewLine.ReviewLineState;
            ReviewerType = reviewLine.ReviewerType;
            Order = reviewLine.Order;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DgwmWorkflowPreviousReviewAction"/> class.
        /// </summary>
        /// <remarks>
        /// Paramtereless constructor required by EF for model binding.
        /// </remarks>
        protected DgwmWorkflowPreviousReviewAction()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the workflow in context of the previous review action.
        /// </summary>
        public virtual DgwmWorkflow Workflow { get; set; }

        /// <summary>
        /// Gets or sets the previous reviewer.
        /// </summary>
        public virtual User Reviewer { get; set; }

        /// <summary>
        /// Gets or sets the Reviewer type.
        /// </summary>
        public DgwmReviewerType ReviewerType { get; set; }

        /// <summary>
        /// Gets or sets the action of the previous review.
        /// </summary>
        public DgwmWorkflowReviewLineState ReviewAction { get; set; }

        /// <summary>
        /// Gets or sets the order of the review in the current workflow process.
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Method changing the previous review action.
        /// </summary>
        /// <param name="reviewLine">The <see cref="DgwmWorkflowReviewLine"/> to build the model with.</param>
        public void SetPreviousReviewAction(DgwmWorkflowReviewLine reviewLine)
        {
            if (reviewLine == null)
            {
                throw new ArgumentNullException(nameof(reviewLine), "Cannot be null.");
            }

            Reviewer = reviewLine.Reviewer;
            Workflow = reviewLine.Workflow;
            ReviewAction = reviewLine.ReviewLineState;
            ReviewerType = reviewLine.ReviewerType;
            Order = reviewLine.Order;
        }
    }
}
