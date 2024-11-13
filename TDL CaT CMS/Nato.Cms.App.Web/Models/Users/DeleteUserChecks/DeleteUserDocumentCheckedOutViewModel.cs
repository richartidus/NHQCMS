using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.App.Web.Models.BackgroundTasks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Interfaces;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for delete <see cref="User"/> - Document checked out check.
    /// </summary>
    public class DeleteUserDocumentCheckedOutViewModel : IDeleteUserViewModel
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
                .UserBackgroundTask
                .CheckedOutDocuments.Where(r => r.Archived == false)
                .Select(c => new DeleteUserDocumentCheckedOutItemViewModel(c.CheckedOutDocument)
                {
                    CheckedOutUserId = UserId
                });

            DeleteUserBackgroundTaskViewModel = new DeleteUserBackgroundTaskViewModel
            {
                BackgroundTaskState = deleteUserDocumentCheckedOutRequest.UserBackgroundTask.BackgroundTaskState,
                OriginatorId = deleteUserDocumentCheckedOutRequest.UserBackgroundTask.Owner.Id,
                OriginatorEmail = deleteUserDocumentCheckedOutRequest.UserBackgroundTask.Owner.Email,
                OriginatorDisplayName = deleteUserDocumentCheckedOutRequest.UserBackgroundTask.Owner.DisplayName
            };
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
        public bool CanBeDeleted
        {
            get
            {
                return DeleteUserBackgroundTaskViewModel.BackgroundTaskState == BackgroundTaskState.Waiting &&
                    (Documents == null ||
                    Documents.Any() == false);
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

                if (Documents != null &&
                    Documents.Any())
                {
                    returnResult = Documents.Count();
                }

                return returnResult;
            }
        }

        /// <summary>
        /// Gets the <see cref="DeleteUserRequestType"/> of the <see cref="IDeleteUserViewModel"/>.
        /// </summary>
        public DeleteUserRequestType RequestType => DeleteUserRequestType.DocumentCheckedOut;

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> being deleted.
        /// </summary>
        [Required]
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> being deleted.
        /// </summary>

        public int ViewingUserId { get; set; }

        /// <summary>
        /// Gets or sets the Background Task State.
        /// </summary>
        public DeleteUserBackgroundTaskViewModel DeleteUserBackgroundTaskViewModel { get; set; }
    }
}