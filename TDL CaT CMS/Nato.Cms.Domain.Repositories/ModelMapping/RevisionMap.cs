using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class RevisionMap : EntityTypeConfiguration<Revision>
    {
        public RevisionMap()
        {
            ToTable(nameof(Revision));

            HasKey(fr => fr.Id);
            HasRequired(fr => fr.Classification);
            HasRequired(fr => fr.Releasability);
            Property(fr => fr.RevisionNumber).IsRequired();
            Property(f => f.Status).IsRequired();
        }
    }
}
