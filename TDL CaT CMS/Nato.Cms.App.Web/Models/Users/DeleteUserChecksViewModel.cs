using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;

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
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        public DeleteUserChecksViewModel(User user)
        {
            user.EnsureNotNull(nameof(user));

            UserId = user.Id;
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
        /// Gets or sets the view model to be used for the document reviewer warning panel.
        /// </summary>
        [Required]
        public DeleteUserDocumentReviewerViewModel DocumentReviewerViewModel { get; set; }

        /// <summary>
        /// Gets a value indicating whether to show the warning panels on the delete user checks modal or not.
        /// </summary>
        public bool ShowWarnings
        {
            get
            {
                var returnResult = false;
                if ((MeetingAttendeeViewModel != null &&
                    MeetingAttendeeViewModel.NumberOfMeetings > 0) ||
                    (CalendarEventsViewModel != null &&
                    CalendarEventsViewModel.NumberOfCalendarEvents > 0) ||
                    (DocumentReviewerViewModel != null &&
                    DocumentReviewerViewModel.NumberOfReviewLines > 0))
                {
                    returnResult = true;
                }

                return returnResult;
            }
        }
    }
}