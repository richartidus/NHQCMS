using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    /// <summary>
    /// Maps the meeting entity into the database
    /// </summary>
    public class MeetingModelMap : EntityTypeConfiguration<Meeting>
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public MeetingModelMap()
        {
            ToTable("Meeting");
            HasKey(meeting => meeting.Id);

            Property(meeting => meeting.Start).IsRequired();
            Property(meeting => meeting.End).IsRequired();
            Property(meeting => meeting.Number).IsRequired();
            HasRequired(meeting => meeting.Group);
        }
    }
}
