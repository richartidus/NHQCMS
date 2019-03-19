using System.Collections.Generic;
using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// Request object with details of all the future or current <see cref="Meeting"/>s where the <see cref="User"/> is on the list of <see cref="Meeting.Attendees"/>.
    /// </summary>
    public class DeleteUserMeetingAttendeeRequest : IDeleteUserRequest
    {
        /// <summary>
        /// Gets or sets the <see cref="Meeting"/>s where the <see cref="User"/> is on the list of <see cref="Meeting.Attendees"/>.
        /// </summary>
        public IEnumerable<Meeting> ActiveMeetingsUserIsAttending { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/>.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> can be deleted.
        /// </summary>
        public bool CanBeDeleted => true;


        /// <summary>
        /// Gets the delete user request type.
        /// </summary>
        public DeleteUserRequestType RequestType => DeleteUserRequestType.MeetingAttendee;
    }
}
