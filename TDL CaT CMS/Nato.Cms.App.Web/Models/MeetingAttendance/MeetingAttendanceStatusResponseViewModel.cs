using System.ComponentModel;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;

namespace Nato.Cms.App.Web.Models.MeetingAttendance
{
    /// <summary>
    /// Represents a request to change the status of attendance for a <see cref="Meeting"/>.
    /// </summary>
    public class MeetingAttendanceStatusResponseViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendanceStatusResponseViewModel"/> class.
        /// </summary>
        /// <remarks>Required by MVC.</remarks>
        public MeetingAttendanceStatusResponseViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Meeting"/> that the attendance status is being changed for.
        /// </summary>
        public int MeetingId { get; set; }

        /// <summary>
        /// Gets or sets the attendance status for the <see cref="User"/>.
        /// </summary>
        public MeetingAttendanceStatus AttendanceStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is the users first meeting.
        /// </summary>
        [DisplayName("First meeting")]
        public bool FirstMeeting { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is the users last meeting.
        /// </summary>
        [DisplayName("Last meeting")]
        public bool LastMeeting { get; set; }
    }
}