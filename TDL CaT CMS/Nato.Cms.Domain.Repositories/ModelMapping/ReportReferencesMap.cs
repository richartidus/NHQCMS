using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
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
