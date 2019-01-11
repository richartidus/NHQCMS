using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for delete <see cref="User"/> - <see cref="Meeting.Attendees"/> warning.
    /// </summary>
    public class DeleteUserMeetingAttendeeViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserMeetingAttendeeViewModel"/> class.
        /// </summary>
        /// <param name="meetingAttendeeRequest">The domain model to initialize the view model with.</param>
        public DeleteUserMeetingAttendeeViewModel(DeleteUserMeetingAttendeeRequest meetingAttendeeRequest)
        {
            meetingAttendeeRequest.EnsureNotNull(nameof(meetingAttendeeRequest));
            UserId = meetingAttendeeRequest.UserId;
            Meetings = meetingAttendeeRequest.ActiveMeetingsUserIsAttending
                .Select(meeting => new DeleteUserMeetingAttendeeItemViewModel(meeting))
                .AsEnumerable();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserMeetingAttendeeViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DeleteUserMeetingAttendeeViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="Meeting"/>(s) that the <see cref="User"/> is on the list of <see cref="Meeting.Attendees"/>.
        /// </summary>
        public IEnumerable<DeleteUserMeetingAttendeeItemViewModel> Meetings { get; set; }

        /// <summary>
        /// Gets the number of <see cref="Meeting"/>(s) that the user being deleted is attending.
        /// </summary>
        public int NumberOfMeetings
        {
            get
            {
                var returnResult = 0;
                if (Meetings != null
                    && Meetings.Any())
                {
                    returnResult = Meetings.Count();
                }

                return returnResult;
            }
        }

        /// <summary>
        /// Gets a value indicating whether to show the panel or not.
        /// </summary>
        public bool ShowPanel
        {
            get
            {
                var returnResult = false;
                if (NumberOfMeetings > 0)
                {
                    returnResult = true;
                }

                return returnResult;
            }
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> being deleted.
        /// </summary>
        public int UserId { get; set; }
    }
}