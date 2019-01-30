using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.DGWMWorkflow
{
    /// <summary>
    /// Class resembling a single review line in the workflow process
    /// </summary>
    public class DgwmWorkflowReviewLine : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DgwmWorkflowReviewLine"/> class.
        /// </summary>
        /// <param name="reviewer">Reviewer of the review line</param>
        /// <param name="reviewerType">The type of reviewer that is reviewing the workflow</param>
        /// <param name="reviewLineState">The current state of the workflow</param>
        public DgwmWorkflowReviewLine(
            DgwmReviewerType reviewerType,
            DgwmWorkflowReviewLineState reviewLineState = DgwmWorkflowReviewLineState.PendingAction,
            User reviewer = null)
        {
            if (reviewer != null)
            {
                Reviewer = reviewer;
            }

            ReviewerType = reviewerType;
            ReviewLineState = reviewLineState;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DgwmWorkflowReviewLine"/> class.
        /// </summary>
        /// <param name="id">The Id of the review line</param>
        public DgwmWorkflowReviewLine(int id)
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DgwmWorkflowReviewLine"/> class.
        /// </summary>
        /// <remarks>Entity Framework constructor.</remarks>
        protected DgwmWorkflowReviewLine()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="DgwmWorkflow"/> this line is a part of.
        /// </summary>
        [Column("Workflow_Id")]
        public virtual DgwmWorkflow Workflow { get; set; }

        /// <summary>
        /// Gets or sets the user who is currently reviewing the document.
        /// </summary>
        public virtual User Reviewer { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether that the reviewer cannot be changed for the line.
        /// </summary>
        public bool Readonly { get; set; }

        /// <summary>
        /// Gets or sets the type of reviewer.
        /// </summary>
        public DgwmReviewerType ReviewerType { get; set; }

        /// <summary>
        /// Gets or sets the current state of the Review Line.
        /// </summary>
        public DgwmWorkflowReviewLineState ReviewLineState { get; set; }

        /// <summary>
        /// Gets or sets a list of comments against the Review Line.
        /// </summary>
        public virtual List<DgwmWorkflowComment> Comments { get; set; }

        /// <summary>
        /// Gets or sets the order of the Review Line in the current workflow process.
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Gets a value indicating whether this <see cref="DgwmWorkflowReviewLine"/> is the first review line in the <see cref="DgwmWorkflow"/>.
        /// </summary>
        public bool IsFirstReviewer => Order == 1;

        /// <summary>
        /// Gets a value indicating whether this <see cref="DgwmWorkflowReviewLine"/> is the last review line in the <see cref="DgwmWorkflow"/>.
        /// </summary>
        public bool IsLastReviewer => Order == Workflow.ReviewerLines.Select(line => line.Order).Max();

        /// <summary>
        /// Gets the <see cref="DgwmWorkflowReviewLine"/> that came before this one.
        /// </summary>
        /// <returns>Previous review line (or null if this is the first line).</returns>
        public DgwmWorkflowReviewLine GetPrevious()
        {
            var previousReviewLine = default(DgwmWorkflowReviewLine);

            if (Order != 1)
            {
                var previousOrderNumber = Order - 1;
                previousReviewLine = Workflow.ReviewerLines.Single(reviewLine =>
                    reviewLine.Order == previousOrderNumber);
            }

            return previousReviewLine;
        }

        /// <summary>
        /// Gets the <see cref="DgwmWorkflowReviewLine"/> that came before this one
        /// (excluding any that have a state of NotRequired).
        /// </summary>
        /// <returns>Previous review line with a status that is not NotRequired (or null if this is the first line).</returns>
        public DgwmWorkflowReviewLine GetPreviousExcludingNotRequired()
        {
            var previousReviewLine = default(DgwmWorkflowReviewLine);

            if (Order != 1)
            {
                var previousOrderNumber = Order - 1;
                previousReviewLine = Workflow.ReviewerLines.SingleOrDefault(reviewLine =>
                    reviewLine.Order == previousOrderNumber);

                if (previousReviewLine != null
                    && previousReviewLine.ReviewLineState == DgwmWorkflowReviewLineState.NotRequired)
                {
                    // The previous line is not required. Ignore it and get it's previous line instead.
                    previousReviewLine = previousReviewLine.GetPreviousExcludingNotRequired();
                }
            }

            return previousReviewLine;
        }
    }
}
