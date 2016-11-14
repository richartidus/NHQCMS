using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps the meeting entity into the database
    /// </summary>
    public class MeetingModelMap : EntityTypeConfiguration<Meeting>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingModelMap"/> class.
        /// </summary>
        public MeetingModelMap()
        {
            ToTable("Meeting");
            HasKey(meeting => meeting.Id);

            Property(meeting => meeting.Start).IsRequired();
            Property(meeting => meeting.End).IsRequired();
            Property(meeting => meeting.Number).IsRequired();
            HasMany(meeting => meeting.Attendees)
                .WithMany()
                .Map(mappingConfiguration => mappingConfiguration
                    .ToTable("MeetingAttendees"));
            HasRequired(meeting => meeting.Group);
        }
    }
}
