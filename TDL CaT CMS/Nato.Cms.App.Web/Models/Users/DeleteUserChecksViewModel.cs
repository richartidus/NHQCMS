using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// View model for checks to see if a <see cref="User"/> can be deleted.
    /// </summary>
    public class DeleteUserChecksViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserChecksViewModel"/> class.
        /// </summary>
        /// <param name="deleteUserRequest">The domain model to initialize the view model with.</param>
        public DeleteUserChecksViewModel(DeleteUserRequest deleteUserRequest)
        {
            if (deleteUserRequest == null)
            {
                throw new ArgumentNullException(nameof(deleteUserRequest), "Cannot be null");
            }

            UserId = deleteUserRequest.User.Id;
            GlobalRoleHolderModel = new DeleteUserGlobalRoleHolderViewModel(deleteUserRequest.GlobalRoleCheck);
            DocumentOriginatorCheckModel = new DeleteUserDocumentOriginatorViewModel(deleteUserRequest.DocumentOriginatorCheck);
            DeleteUserHeadOfBranchViewModel = new DeleteUserHeadOfBranchViewModel(deleteUserRequest.HeadOfBranchCheck);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserChecksViewModel"/> class.
        /// </summary>
        public DeleteUserChecksViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> to delete.
        /// </summary>
        [Required]
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the view model to be used for the Global Role Holder panel.
        /// </summary>
        [Required]
        public DeleteUserGlobalRoleHolderViewModel GlobalRoleHolderModel { get; set; }

        /// <summary>
        /// Gets or sets the view moel to be used for the Document Originator panel.
        /// </summary>
        [Required]
        public DeleteUserDocumentOriginatorViewModel DocumentOriginatorCheckModel { get; set; }

        /// <summary>
        /// Gets or sets the view model to be used for the Head of Branch panel
        /// </summary>
        public DeleteUserHeadOfBranchViewModel DeleteUserHeadOfBranchViewModel { get; set; }

        /// <summary>
        /// Gets the total number of actions required.
        /// </summary>
        public int TotalActionsRequired
        {
            get
            {
                return GlobalRoleHolderModel.ActionsRequired +
                    DocumentOriginatorCheckModel.ActionsRequired +
                    DeleteUserHeadOfBranchViewModel.ActionsRequired;
            }
        }
    }
}