using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single <see cref="Meeting"/> that the <see cref="User"/> being deleted is on the list of <see cref="Meeting.Attendees"/>.
    /// </summary>
    public class DeleteUserMeetingAttendeeItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserMeetingAttendeeItemViewModel"/> class.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to initialize the <see cref="DeleteUserMeetingAttendeeItemViewModel"/> with.</param>
        public DeleteUserMeetingAttendeeItemViewModel(Meeting meeting)
        {
            meeting.EnsureNotNull(nameof(meeting));
            Group = meeting.Group;
            Start = meeting.Start;
            End = meeting.End;
            Location = meeting.Location;
        }

        /// <summary>
        /// Gets the <see cref="Group"/> that the <see cref="Meeting"/> is for.
        /// </summary>
        public Group Group { get; private set; }

        /// <summary>
        /// Gets the <see cref="Meeting.Start"/>.
        /// </summary>
        public DateTime Start { get; private set; }

        /// <summary>
        /// Gets the <see cref="Meeting.End"/>.
        /// </summary>
        public DateTime End { get; private set; }

        /// <summary>
        /// Gets the <see cref="Meeting.Location"/>.
        /// </summary>
        public string Location { get; private set; }

        /// <summary>
        /// Gets the Id of the <see cref="Meeting"/>.
        /// </summary>
        [Required]
        public int? Id { get; private set; }
    }
}