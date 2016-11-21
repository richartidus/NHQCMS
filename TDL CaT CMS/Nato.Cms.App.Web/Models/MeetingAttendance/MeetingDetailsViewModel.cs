using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;

namespace Nato.Cms.App.Web.Models.MeetingAttendance
{
    /// <summary>
    /// Represents the details of a <see cref="Meeting"/> for a Meeting Attendance.
    /// </summary>
    public class MeetingDetailsViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingDetailsViewModel"/> class.
        /// </summary>
        /// <param name="meeting">The meeting that the attendance list is for.</param>
        /// <param name="attendanceStatus">Value indicating whether the <see cref="User"/> is attending the meeting.</param>
        public MeetingDetailsViewModel(Meeting meeting, MeetingAttendanceStatus attendanceStatus)
        {
            if (meeting == null)
            {
                throw new ArgumentNullException(nameof(meeting), "Meeting cannot be null.");
            }

            MeetingId = meeting.Id;
            MeetingName = $"{NumberOrdinal.Ordinal(meeting.Number)} {meeting.Group.Name} Meeting";
            MeetingLocation = meeting.Location;
            Host = meeting.Host.Name;
            MeetingStartTime = meeting.Start;
            MeetingEndTime = meeting.End;
            AttendanceStatus = attendanceStatus;
            MeetingIsOpen = meeting.Status == MeetingStatus.Open;
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Meeting"/>.
        /// </summary>
        public int MeetingId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="Meeting"/> is current.
        /// </summary>
        public bool MeetingIsOpen { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="Meeting"/>.
        /// </summary>
        [Display(Name = "Meeting")]
        public string MeetingName { get; set; }

        /// <summary>
        /// Gets or sets the location of the <see cref="Meeting"/>.
        /// </summary>
        [Display(Name = "Location")]
        public string MeetingLocation { get; set; }

        /// <summary>
        /// Gets or sets the host of the <see cref="Meeting"/>.
        /// </summary>
        public string Host { get; set; }

        /// <summary>
        /// Gets or sets the start time of the <see cref="Meeting"/>.
        /// </summary>
        public DateTime MeetingStartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time of the <see cref="Meeting"/>.
        /// </summary>
        public DateTime MeetingEndTime { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="User"/> is attending the meeting.
        /// </summary>
        public MeetingAttendanceStatus AttendanceStatus { get; set; }

        /// <summary>
        /// Gets the display value for the attendance status.
        /// </summary>
        public string AttendanceStatusDisplay => GetAttendanceStatusDisplayValue();

        /// <summary>
        /// Retrieve the display value for the attendance status.
        /// </summary>
        /// <returns>The display value for the attendance status.</returns>
        private string GetAttendanceStatusDisplayValue()
        {
            var displayValue = string.Empty;

            if (AttendanceStatus == MeetingAttendanceStatus.Going)
            {
                displayValue = MeetingIsOpen ? "Attending" : "Attended";
            }
            else
            {
                displayValue = MeetingIsOpen ? "Not Attending" : "Not Attended";
            }

            return displayValue;
        }
    }
}