using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Meetings;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps the <see cref="MeetingAttendee"/> entitity into the database.
    /// </summary>
    internal class MeetingAttendeeMap : EntityTypeConfiguration<MeetingAttendee>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendeeMap"/> class.
        /// </summary>
        public MeetingAttendeeMap()
        {
            ToTable(nameof(MeetingAttendee));

            HasKey(meetingAttendee => meetingAttendee.Id);
            HasRequired(meetingAttendee => meetingAttendee.Meeting);
            HasRequired(meetingAttendee => meetingAttendee.User);
        }
    }
}
