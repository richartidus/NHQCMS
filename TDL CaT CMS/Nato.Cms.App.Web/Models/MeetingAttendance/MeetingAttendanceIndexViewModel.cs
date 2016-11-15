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
        /// <remarks>This will ensure the <see cref="HasMeeting"/> property is set to false.</remarks>
        public MeetingAttendanceIndexViewModel()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendanceIndexViewModel"/> class.
        /// </summary>
        /// <param name="meeting">Meeting to construct the view model with.</param>
        /// <param name="status">The status of the attendance of the <see cref="User"/>.</param>
        public MeetingAttendanceIndexViewModel(Meeting meeting, MeetingAttendanceStatus status)
        {
            MeetingDetails = new MeetingDetailsViewModel(meeting, status);
        }

        /// <summary>
        /// Gets a value indicating whether a <see cref="Meeting"/>
        /// has been used to create the view model.
        /// </summary>
        public bool HasMeeting
        {
            get
            {
                return MeetingDetails != null;
            }
        }

        /// <summary>
        /// Gets or sets the details of the <see cref="Meeting"/>.
        /// </summary>
        public MeetingDetailsViewModel MeetingDetails { get; set; }
    }
}