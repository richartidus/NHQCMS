using Nato.Cms.Domain.Repositories.Constants;
using Nato.Cms.Models.Domain;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    class ReportAgendaItemMap : EntityTypeConfiguration<ReportAgendaItem>
    {
        public ReportAgendaItemMap()
        {
            ToTable("ReportAgendaItem");
            HasKey(reportAgendaItem => reportAgendaItem.Id);

            Property(reportAgendaItem => reportAgendaItem.Name)
                .IsRequired()
                .HasMaxLength(new MeetingManagementConstants().GetMaximumLength);

            Property(reportAgendaItem => reportAgendaItem.Position)
                .IsRequired();

            Property(reportAgendaItem => reportAgendaItem.IsDeleted)
                .IsRequired();

            this.Ignore(reportAgendaItem => reportAgendaItem.ActionItems);
        }
    }
}
