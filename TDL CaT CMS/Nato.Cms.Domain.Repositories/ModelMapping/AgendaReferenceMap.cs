using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class AgendaReferenceMap : EntityTypeConfiguration<AgendaReferences>
    {
        public AgendaReferenceMap()
        {
            ToTable("References");
            HasKey(reference => reference.Id);

            Property(reference => reference.Position)
                .IsRequired();

            Property(reference => reference.AgendaItemId)
                .IsRequired();

            Property(reference => reference.RevisionId)
                .IsRequired();
        }
    }
}
