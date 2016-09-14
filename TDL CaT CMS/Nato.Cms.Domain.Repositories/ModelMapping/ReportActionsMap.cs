using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Repositories.Constants;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    public class ReportActionsMap : EntityTypeConfiguration<RecordAction>
    {
        public ReportActionsMap()
        {
            ToTable("ReportAction");
            HasKey(action => action.Id);

            Property(action => action.Description)
                .IsRequired()
                .HasMaxLength(MeetingManagementConstants.MaximumLength);

            Property(action => action.ReportAgendaItemId)
                .IsRequired();
        }
    }
}
