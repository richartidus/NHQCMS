using Nato.Cms.Models.Domain;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    public class ReportReferencesMap : EntityTypeConfiguration<ReportReferences>
    {
        public ReportReferencesMap()
        {
            ToTable("ReportReference");
            HasKey(reference => reference.Id);

            Property(reference => reference.DocumentId)
                .IsRequired();

            Property(reference => reference.DocumentTypeId)
                .IsRequired();

            Property(reference => reference.ReportAgendaItemId)
                .IsRequired();
        }
        
    }
}
