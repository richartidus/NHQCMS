using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;

namespace Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Exceptions
{
    /// <summary>
    /// Exception indicating that a <see cref="User"/> cannot attend a <see cref="Meeting"/>.
    /// </summary>
    public class UserCannotAttendMeetingException : BasePermissionException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserCannotAttendMeetingException"/> class.
        /// </summary>
        /// <param name="message">Message describing the exception.</param>
        public UserCannotAttendMeetingException(string message)
            : base(message)
        {
        }
    }
}
