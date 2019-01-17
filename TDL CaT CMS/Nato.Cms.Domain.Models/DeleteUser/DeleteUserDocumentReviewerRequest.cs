using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.DGWMWorkflow;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The request object with the details of all <see cref="DgwmWorkflowReviewLine"/>s where <see cref="User"/> is a <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
    /// </summary>
    public class DeleteUserDocumentReviewerRequest : BaseDeleteUserRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentReviewerRequest"/> class.
        /// </summary>
        public DeleteUserDocumentReviewerRequest()
        {
        }

        /// <summary>
        /// Gets or sets <see cref="DgwmWorkflowReviewLine"/>s where <see cref="User"/> is a current <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// </summary>
        public IEnumerable<DgwmWorkflowReviewLine> CurrentReviewerLines { get; set; }

        /// <summary>
        /// Gets or sets <see cref="DgwmWorkflowReviewLine"/>s where <see cref="User"/> is not current <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// but they are part of the <see cref="DgwmWorkflow"/> where their decision will be needed.
        /// </summary>
        public IEnumerable<DgwmWorkflowReviewLine> ReviewerLines { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> is valid to be deleted in the context of being current <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// </summary>
        public override bool CanBeDeleted
        {
            get
            {
                return CurrentReviewerLines == null ||
                    CurrentReviewerLines.Count() == 0;
            }
        }
    }
}