using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for delete <see cref="User"/> - Document checked out check.
    /// </summary>
    public class DeleteUserDocumentCheckedOutViewModel : BaseDeleteUserChecksModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentCheckedOutViewModel"/> class.
        /// </summary>
        /// <param name="deleteUserDocumentCheckedOutRequest">The domain model to initialize the view model with.</param>
        public DeleteUserDocumentCheckedOutViewModel(DeleteUserDocumentCheckedOutRequest deleteUserDocumentCheckedOutRequest)
        {
            deleteUserDocumentCheckedOutRequest.EnsureNotNull(nameof(deleteUserDocumentCheckedOutRequest));

            UserId = deleteUserDocumentCheckedOutRequest.UserId;
            Documents = deleteUserDocumentCheckedOutRequest
                .CheckedOutDocuments
                .Select(document => new DeleteUserDocumentCheckedOutItemViewModel(document)
                {
                    CheckedOutUserId = UserId
                });
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentCheckedOutViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DeleteUserDocumentCheckedOutViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the documents that are checked out to the <see cref="User"/>.
        /// </summary>
        public IEnumerable<DeleteUserDocumentCheckedOutItemViewModel> Documents { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> has documents checked out to them or not.
        /// </summary>
        public override bool CanBeDeleted
        {
            get
            {
                return Documents == null ||
                    Documents.Any() == false;
            }
        }

        /// <summary>
        /// Gets the number of actions required.
        /// </summary>
        public override int ActionsRequired
        {
            get
            {
                var returnResult = 0;

                if (Documents != null &&
                    Documents.Any())
                {
                    returnResult = Documents.Count();
                }

                return returnResult;
            }
        }
    }
}