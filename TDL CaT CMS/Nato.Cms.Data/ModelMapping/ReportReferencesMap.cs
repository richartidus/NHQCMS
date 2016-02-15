using Nato.Cms.Models.Domain;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    public class ReportReferencesMap : EntityTypeConfiguration<ReportReference>
    {
        public ReportReferencesMap()
        {
            ToTable("ReportReference");
            HasKey(reference => reference.Id);

            Property(reference => reference.RevisionId)
                .IsRequired();

            Property(reference => reference.ReportAgendaItemId)
                .IsRequired();
        }
        
    }
}
