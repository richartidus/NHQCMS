using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Extensions;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.App.Web.Models.Calendar
{
    /// <summary>
    /// Represents specifically viewing a <see cref="Meeting"/> related <see cref="ICalendarEvent"/>.
    /// </summary>
    public class ViewMeetingCalendarEventViewModel : ViewCalendarEventViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ViewMeetingCalendarEventViewModel"/> class.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to construct the view model with.</param>
        /// <param name="meeting">Meeting to construct view model with.</param>
        /// <param name="attendanceStatus">The status of whether the user is attending.</param>
        public ViewMeetingCalendarEventViewModel(
            ICalendarEvent calendarEvent,
            Meeting meeting,
            MeetingAttendanceStatus attendanceStatus)
            : base(calendarEvent)
        {
            if (calendarEvent.EventScope != CalendarEventScope.Meeting)
            {
                throw new ArgumentException("Calendar Event must be of the Meeting type.", nameof(calendarEvent));
            }

            if (meeting == null)
            {
                throw new ArgumentNullException(nameof(meeting), "Meeting cannot be null.");
            }

            MeetingId = meeting.Id;
            AttendanceStatus = attendanceStatus.GetAttendanceStatusDisplayValue(meeting);
            IsAttendingMeeting = calendarEvent.IsAttendingMeeting;
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Meeting"/>.
        /// </summary>
        public int MeetingId { get; set; }

        /// <summary>
        /// Gets or sets the attendance status of the <see cref="Meeting"/>.
        /// </summary>
        [Display(Name = "Attendance")]
        public string AttendanceStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the use can only view the meeting details or not.
        /// </summary>
        public bool IsAttendingMeeting { get; set; }
    }
}