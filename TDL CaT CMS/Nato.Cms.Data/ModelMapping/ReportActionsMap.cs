using Nato.Cms.Models.Domain;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    public class ReportActionsMap : EntityTypeConfiguration<ReportActions>
    {
        public ReportActionsMap()
        {
            ToTable("ReportAction");
            HasKey(action => action.Id);

            Property(action => action.Description)
                .IsRequired();

            Property(action => action.ReportAgendaItemId)
                .IsRequired();
        }
    }
}
