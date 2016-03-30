using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Repositories.Constants;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ReportAgendaItemMap : EntityTypeConfiguration<ReportAgendaItem>
    {
        public ReportAgendaItemMap()
        {
            ToTable("ReportAgendaItem");
            HasKey(reportAgendaItem => reportAgendaItem.Id);

            Property(reportAgendaItem => reportAgendaItem.Name)
                .IsRequired()
                .HasMaxLength(MeetingManagementConstants.MaximumLength);

            Property(reportAgendaItem => reportAgendaItem.Position)
                .IsRequired();

            Property(reportAgendaItem => reportAgendaItem.IsDeleted)
                .IsRequired();

            Ignore(reportAgendaItem => reportAgendaItem.ActionItems);
        }
    }
}
