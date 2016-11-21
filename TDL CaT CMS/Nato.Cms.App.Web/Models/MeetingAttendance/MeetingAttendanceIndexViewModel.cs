using System.Web.Mvc;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;

namespace Nato.Cms.App.Web.Models.MeetingAttendance
{
    /// <summary>
    /// View model for the Index page of a Meeting Attendance.
    /// </summary>
    public class MeetingAttendanceIndexViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendanceIndexViewModel"/> class.
        /// </summary>
        /// <param name="meeting">Meeting to construct the view model with.</param>
        /// <param name="status">The status of the attendance of the <see cref="User"/>.</param>
        public MeetingAttendanceIndexViewModel(Meeting meeting, MeetingAttendanceStatus status)
        {
            MeetingDetails = new MeetingDetailsViewModel(meeting, status);
            AvailableMeetings = new SelectList(meeting.Group.GetAllNewOpenAndClosedMeetings(), "Id", "Number");
        }

        /// <summary>
        /// Gets or sets the details of the <see cref="Meeting"/>.
        /// </summary>
        public MeetingDetailsViewModel MeetingDetails { get; set; }

        /// <summary>
        /// Gets or sets the available meetings that can be shown.
        /// </summary>
        public SelectList AvailableMeetings { get; set; }
    }
}