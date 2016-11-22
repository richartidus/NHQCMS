using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Extensions
{
    /// <summary>
    /// Extensions for the <see cref="MeetingAttendanceStatus"/> enum.
    /// </summary>
    public static class MeetingAttendanceStatusExtensions
    {
        /// <summary>
        /// Retrieve the display value for the <see cref="MeetingAttendanceStatus"/>, depending on the
        /// state of the <see cref="Meeting"/>.
        /// </summary>
        /// <param name="attendanceStatus">Attendance status to determine value for.</param>
        /// <param name="meeting">Meeting to determine value for.</param>
        /// <returns>The display value for the <see cref="MeetingAttendanceStatus"/> provided.</returns>
        public static string GetAttendanceStatusDisplayValue(this MeetingAttendanceStatus attendanceStatus, Meeting meeting)
        {
            var meetingIsOpen = meeting.Status == MeetingStatus.Open;

            var displayValue = string.Empty;

            if (attendanceStatus == MeetingAttendanceStatus.Going)
            {
                displayValue = meetingIsOpen ? "Attending" : "Attended";
            }
            else
            {
                displayValue = meetingIsOpen ? "Not Attending" : "Not Attended";
            }

            return displayValue;
        }
    }
}
