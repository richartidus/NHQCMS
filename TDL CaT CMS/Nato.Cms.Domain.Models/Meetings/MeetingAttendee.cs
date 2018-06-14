using System.ComponentModel;

namespace Nato.Cms.Domain.Models.Meetings
{
    /// <summary>
    /// Initializes a new instance of <see cref="MeetingAttendee"/>.
    /// </summary>
    public class MeetingAttendee : DataStoreEntityBase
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
        /// Gets or sets a value indicating whether it is a user's first meeting.
        /// </summary>
        [DisplayName("First meeting")]
        public bool IsFirstMeeting { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether it is a user's last meeting.
        /// </summary>
        [DisplayName("Last meeting")]
        public bool IsLastMeeting { get; set; }
    }
}
