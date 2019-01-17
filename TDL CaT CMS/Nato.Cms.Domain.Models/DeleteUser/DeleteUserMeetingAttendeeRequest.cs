using System.Collections.Generic;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// Request object with details of all the future or current <see cref="Meeting"/>s where the <see cref="User"/> is on the list of <see cref="Meeting.Attendees"/>.
    /// </summary>
    public class DeleteUserMeetingAttendeeRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserMeetingAttendeeRequest"/> class.
        /// </summary>
        public DeleteUserMeetingAttendeeRequest()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="Meeting"/>s where the <see cref="User"/> is on the list of <see cref="Meeting.Attendees"/>.
        /// </summary>
        public IEnumerable<Meeting> ActiveMeetingsUserIsAttending { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/>.
        /// </summary>
        public int UserId { get; set; }
    }
}
