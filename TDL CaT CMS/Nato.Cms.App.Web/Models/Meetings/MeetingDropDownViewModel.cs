using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports;

namespace Nato.Cms.App.Web.Models.Meetings
{
    /// <summary>
    /// View model for the actions drop-down menu of a <see cref="Meeting"/>.
    /// </summary>
    public class MeetingDropDownViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingDropDownViewModel"/> class.
        /// </summary>
        /// <param name="meeting"><see cref="Meeting"/> the drop-down is for.</param>
        public MeetingDropDownViewModel(Meeting meeting)
        {
            if (meeting == null)
            {
                throw new ArgumentNullException(nameof(meeting));
            }

            MeetingId = meeting.Id;
            MeetingStatus = meeting.Status;
            HasAgenda = meeting.Agenda != null;
            HasClosedAgenda = meeting.Agenda != null && meeting.Agenda.IsClosed;
            MeetingIsManuallyOpenable = meeting.CanManuallyOpen;
        }

        /// <summary>
        /// Gets the ID of the <see cref="Meeting"/>.
        /// </summary>
        public int MeetingId { get; }

        /// <summary>
        /// Gets the status of the <see cref="Meeting"/>.
        /// </summary>
        public MeetingStatus MeetingStatus { get; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="Meeting"/> has an <see cref="Agenda"/>.
        /// </summary>
        public bool HasAgenda { get; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="Meeting"/> has a closed <see cref="Agenda"/>.
        /// </summary>
        public bool HasClosedAgenda { get; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="Meeting"/> can be manually opened.
        /// </summary>
        public bool MeetingIsManuallyOpenable { get; }
    }
}