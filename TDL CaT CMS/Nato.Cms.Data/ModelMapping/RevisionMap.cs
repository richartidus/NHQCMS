using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class RevisionMap:EntityTypeConfiguration<CapabilityTeamDocumentRevision>
    {
        public RevisionMap()
        {
            ToTable("Revision");
            HasKey(fr => fr.Id);
            HasRequired(fr => fr.Classification);
            HasRequired(fr => fr.Releasability);
            Property(fr => fr.RevisionNumber).IsRequired();
            HasRequired(fr => fr.Meeting);
            Property(f => f.Status).IsRequired();
        }
    }
}
