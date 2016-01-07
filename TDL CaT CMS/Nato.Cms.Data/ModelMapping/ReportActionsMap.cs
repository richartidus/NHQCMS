using Nato.Cms.Domain.Repositories.Constants;
using Nato.Cms.Models.Domain;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    public class ReportActionsMap : EntityTypeConfiguration<ReportAction>
    {
        public ReportActionsMap()
        {
            ToTable("ReportAction");
            HasKey(action => action.Id);

            Property(action => action.Description)
                .IsRequired()
                .HasMaxLength(new MeetingManagementConstants().GetMaximumLength);

            Property(action => action.ReportAgendaItemId)
                .IsRequired();
        }
    }
}
