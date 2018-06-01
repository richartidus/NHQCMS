using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Meetings
{
    /// <summary>
    /// Initializes a new instance of <see cref="MeetingAttendee"/>.
    /// </summary>
    public class MeetingAttendee
    {
        /// <summary>
        /// Gets or sets the Id of the <see cref="MeetingAttendee"/>.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="User"/>.
        /// </summary>
        public virtual User User { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Meeting"/>.
        /// </summary>
        public virtual Meeting Meeting { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="MeetingType"/>.
        /// </summary>
        public MeetingType MeetingType { get; set; }
    }
}
