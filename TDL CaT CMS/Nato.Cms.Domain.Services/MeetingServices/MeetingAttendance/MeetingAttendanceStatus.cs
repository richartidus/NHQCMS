using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance
{
    /// <summary>
    /// Represents a <see cref="User"/>s reponse to whether they are attending a <see cref="Meeting"/>.
    /// </summary>
    public enum MeetingAttendanceStatus
    {
        /// <summary>
        /// Indicates that a <see cref="User"/> is not attending a <see cref="Meeting"/>.
        /// </summary>
        NotGoing,

        /// <summary>
        /// Indicates that a <see cref="User"/> is attending a <see cref="Meeting"/>.
        /// </summary>
        Going
    }
}
