using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Interfaces;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;
using Nato.Cms.Domain.Models.DGWMWorkflow;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for the document reviewer panel in the delete user checks modal.
    /// </summary>
    public class DeleteUserDocumentReviewerViewModel : IDeleteUserViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentReviewerViewModel"/> class.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserDocumentReviewerRequest"/> to initialize the <see cref="DeleteUserDocumentReviewerViewModel"/>.</param>
        public DeleteUserDocumentReviewerViewModel(DeleteUserDocumentReviewerRequest domainModel)
        {
            domainModel.EnsureNotNull(nameof(domainModel));

            UserId = domainModel.UserId;
            ReviewLines = domainModel
                .ReviewLines
                .Select(reviewLine => new DeleteUserDocumentReviewerItemViewModel(reviewLine));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentReviewerViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DeleteUserDocumentReviewerViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="DgwmWorkflowReviewLine"/>(s) where the <see cref="User"/> being deleted is the current <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// </summary>
        public IEnumerable<DeleteUserDocumentReviewerItemViewModel> ReviewLines { get; set; }

        /// <summary>
        /// Gets the number of <see cref="DgwmWorkflowReviewLine"/>(s) where the <see cref="User"/> being deleted is the <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// </summary>
        public int NumberOfReviewLines
        {
            get
            {
                var returnResult = 0;
                if (ReviewLines != null &&
                    ReviewLines.Any())
                {
                    returnResult = ReviewLines.Count();
                }

                return returnResult;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> can be deleted.
        /// </summary>
        public bool CanBeDeleted
        {
            get
            {
                return ReviewLines == null ||
                    ReviewLines.Any() == false;
            }
        }

        /// <summary>
        /// Gets the number of actions required.
        /// </summary>
        public int ActionsRequired
        {
            get
            {
                var returnResult = 0;

                if (ReviewLines != null &&
                    ReviewLines.Any())
                {
                    returnResult = ReviewLines.Count();
                }

                return returnResult;
            }
        }

        /// <summary>
        /// Gets the <see cref="DeleteUserRequestType"/> of the <see cref="IDeleteUserViewModel"/>.
        /// </summary>
        public DeleteUserRequestType RequestType => DeleteUserRequestType.DocumentReviewer;

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> being deleted.
        /// </summary>
        [Required]
        public int? UserId { get; set; }
    }
}