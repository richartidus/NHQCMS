using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.ModelMapping
{
    class MeetingActionItemMap : EntityTypeConfiguration<MeetingActionItem>
    {
        public MeetingActionItemMap()
        {
            ToTable("MeetingActionItem");

            Property(meetingActionItem => meetingActionItem.Deadline)
                .IsRequired();

            Property(meetingActionItem => meetingActionItem.Description)
                .IsRequired();

            Property(meetingActionItem => meetingActionItem.SilenceProcedure)
                .IsRequired();

             HasRequired(r => r.Meeting)
                .WithMany()
                .WillCascadeOnDelete(false);


             HasRequired(r => r.ReportAgendaItem)
                .WithMany()
                .WillCascadeOnDelete(false);
        }
    }
}
