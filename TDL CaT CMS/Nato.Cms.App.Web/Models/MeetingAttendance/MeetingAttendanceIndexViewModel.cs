using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MeetingAttendance
{
    /// <summary>
    /// View model for the Index page of a Meeting Attendance.
    /// </summary>
    public class MeetingAttendanceIndexViewModel
    {
        /// <summary>
        /// Gets or sets the details of the <see cref="Meeting"/>.
        /// </summary>
        public MeetingDetailsViewModel MeetingDetails { get; set; }
    }
}