using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Models.Domain.DGWMWorkflow
{
    /// <summary>
    /// Class resembling a single review line in the workflow process
    /// </summary>
    public class DgwmWorkflowReviewLine : DataStoreEntityBase
    {
        /// <summary>
        /// User who is currently reviewing the document
        /// </summary>
        public virtual User Reviewer { get; set; }

        /// <summary>
        /// The id of the reviewer
        /// </summary>
        public int? ReviewerId { get; set; }

        /// <summary>
        /// Boolean value indicating that the reviewer cannot be changed for the line
        /// </summary>
        public bool Readonly { get; set; }

        /// <summary>
        /// Type of reviewer
        /// </summary>
        public DgwmReviewerType ReviewerType { get; set; }

        /// <summary>
        /// Current state of the Review Line
        /// </summary>
        public DgwmWorkflowReviewLineState ReviewLineState { get; set; }

        /// <summary>
        /// A list of comments against the Review Line
        /// </summary>
        public virtual List<DgwmWorkflowComment> Comments { get; set; }

        /// <summary>
        /// Order of the Review Line in the current workflow process
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Construct a new review line, via the properties provided
        /// </summary>
        /// <param name="reviewer">Reviewer of the review line</param>
        /// <param name="reviewerType">The type of reviewer that is reviewing the workflow</param>
        /// <param name="reviewLineState">The current state of the workflow</param>
        public DgwmWorkflowReviewLine(DgwmReviewerType reviewerType, DgwmWorkflowReviewLineState reviewLineState = DgwmWorkflowReviewLineState.PendingAction, User reviewer = null)
        {
            if (reviewer != null)
            {
                Reviewer = reviewer;
            }

            ReviewerType = reviewerType;
            ReviewLineState = reviewLineState;

        }

        public DgwmWorkflowReviewLine(int id) : base(id)
        { }

        /// <summary>
        /// Creates a new Review Line
        /// </summary>
        protected DgwmWorkflowReviewLine()
        {

        }
    }
}
