using Nato.Cms.Models.Domain;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    class AgendaReferenceMap : EntityTypeConfiguration<AgendaReferences>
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
