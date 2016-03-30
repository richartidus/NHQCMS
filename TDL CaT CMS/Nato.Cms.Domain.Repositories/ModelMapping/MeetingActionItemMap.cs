using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class MeetingActionItemMap : EntityTypeConfiguration<MeetingActionItem>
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

            HasOptional(r => r.ReportAgendaItem)
                .WithMany();

            HasOptional(r => r.AgendaItem)
                .WithMany();
        }
    }
}
