using System.ComponentModel;

namespace Nato.Cms.Domain.Models.Meetings
{
    /// <summary>
    /// Initializes a new instance of <see cref="MeetingAttendee"/>.
    /// </summary>
    public class MeetingAttendee : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendee"/> class.
        /// </summary>
        /// <param name="id">The database identifier for the account.</param>
        public MeetingAttendee(int id)
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendee"/> class.
        /// </summary>
        public MeetingAttendee()
        {
        }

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
        public bool IsFirstMeeting { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether it is a user's last meeting.
        /// </summary>
        public bool IsLastMeeting { get; set; }
    }
}
