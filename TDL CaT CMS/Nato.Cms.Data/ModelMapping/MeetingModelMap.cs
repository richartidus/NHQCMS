using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.ModelMapping
{
    /// <summary>
    /// Maps the meeting entity into the database
    /// </summary>
    public class MeetingModelMap:EntityTypeConfiguration<Meeting>
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public MeetingModelMap()
        {
            this.ToTable("Meeting");
            this.HasKey(meeting=>meeting.Id);

         
            this.Property(meeting => meeting.Start).IsRequired();
            this.Property(meeting => meeting.End).IsRequired();
            this.Property(meeting => meeting.Number).IsRequired();
            this.HasRequired(meeting => meeting.Group);
            
        }

    }
}
