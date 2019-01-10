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
            GlobalRoleHolderViewModel = new DeleteUserGlobalRoleHolderViewModel(deleteUserRequest.GlobalRoleCheck);
            DocumentOriginatorViewModel = new DeleteUserDocumentOriginatorViewModel(deleteUserRequest.DocumentOriginatorCheck);
            HeadOfBranchViewModel = new DeleteUserHeadOfBranchViewModel(deleteUserRequest.HeadOfBranchCheck);
            LastGroupManagerViewModel = new DeleteUserLastGroupManagerViewModel(deleteUserRequest.LastGroupManagerCheck);
            LastHeadOfDelegationViewModel = new DeleteUserLastHeadOfDelegationViewModel(deleteUserRequest.LastHeadOfDelegationCheck);
            MeetingAttendeeViewModel = new DeleteUserMeetingAttendeeViewModel(deleteUserRequest.MeetingAttendeeCheck);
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
        public DeleteUserGlobalRoleHolderViewModel GlobalRoleHolderViewModel { get; set; }

        /// <summary>
        /// Gets or sets the view moel to be used for the Document Originator panel.
        /// </summary>
        [Required]
        public DeleteUserDocumentOriginatorViewModel DocumentOriginatorViewModel { get; set; }

        /// <summary>
        /// Gets or sets the view model to be used for the Head of Branch panel
        /// </summary>
        [Required]
        public DeleteUserHeadOfBranchViewModel HeadOfBranchViewModel { get; set; }

        /// <summary>
        /// Gets or sets the view model to be used for the last group manager panel
        /// </summary>
        [Required]
        public DeleteUserLastGroupManagerViewModel LastGroupManagerViewModel { get; set; }

        /// <summary>
        /// Gets or sets the view model to be used for the last head of delegation panel
        /// </summary>
        [Required]
        public DeleteUserLastHeadOfDelegationViewModel LastHeadOfDelegationViewModel { get; set; }

        /// <summary>
        /// Gets or sets the view model to be used for the calendar events warning panel.
        /// </summary>
        [Required]
        public DeleteUserCalendarEventsViewModel CalendarEventsViewModel { get; set; }

        /// <summary>
        /// Gets or sets the view model to be used for the meeting attendee warning panel.
        /// </summary>
        [Required]
        public DeleteUserMeetingAttendeeViewModel MeetingAttendeeViewModel { get; set; }

        /// <summary>
        /// Gets the total number of actions required.
        /// </summary>
        public int TotalActionsRequired
        {
            get
            {
                return GlobalRoleHolderViewModel.ActionsRequired +
                    DocumentOriginatorViewModel.ActionsRequired +
                    HeadOfBranchViewModel.ActionsRequired +
                    LastGroupManagerViewModel.ActionsRequired +
                    LastHeadOfDelegationViewModel.ActionsRequired;
            }
        }

        /// <summary>
        /// Gets a value indicating whether to show the warning panels on the delete user checks modal or not.
        /// </summary>
        public bool ShowWarnings
        {
            get
            {
                var returnResult = false;
                if (MeetingAttendeeViewModel.NumberOfMeetings > 0 ||
                    CalendarEventsViewModel.NumberOfCalendarEvents > 0)
                {
                    returnResult = true;
                }

                return returnResult;
            }
        }
    }
}