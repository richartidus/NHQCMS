using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps the meeting entity into the database
    /// </summary>
    public class MeetingMap : EntityTypeConfiguration<Meeting>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingMap"/> class.
        /// </summary>
        public MeetingMap()
        {
            ToTable(nameof(Meeting));

            HasKey(meeting => meeting.Id);

            Property(meeting => meeting.Start).IsRequired();
            Property(meeting => meeting.End).IsRequired();
            Property(meeting => meeting.Number).IsRequired();
            HasMany(meeting => meeting.Attendees);
            HasMany(meeting => meeting.AttendeesOld)
                .WithMany()
                .Map(mappingConfiguration => mappingConfiguration
                    .ToTable($"{nameof(Meeting)}{nameof(Meeting.Attendees)}OLD"));
            HasRequired(meeting => meeting.Group);
        }
    }
}
