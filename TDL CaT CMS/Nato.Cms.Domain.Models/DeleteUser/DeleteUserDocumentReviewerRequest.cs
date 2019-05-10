using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.DeleteUser.Enums;
using Nato.Cms.Domain.Models.DGWMWorkflow;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The request object with the details of all <see cref="DgwmWorkflowReviewLine"/>s where <see cref="User"/> is a <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
    /// </summary>
    public class DeleteUserDocumentReviewerRequest : IDeleteUserRequest
    {
        /// <summary>
        /// Gets or sets <see cref="DgwmWorkflowReviewLine"/>s where <see cref="User"/> is a <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// </summary>
        public IEnumerable<DgwmWorkflowReviewLine> ReviewLines { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/>.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> is valid to be deleted in the context of being current <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// </summary>
        public bool CanBeDeleted
        {
            get
            {
                return ReviewLines == null ||
                    ReviewLines.Count() == 0;
            }
        }

        /// <summary>
        /// Gets the delete user request type.
        /// </summary>
        public DeleteUserRequestType RequestType => DeleteUserRequestType.DocumentReviewer;
    }
}