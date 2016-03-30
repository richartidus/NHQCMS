using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class DocumentMap : EntityTypeConfiguration<Document>
    {
        public DocumentMap()
        {
            ToTable("Document");
            HasKey(d => d.Id);
            Property(d => d.Title).IsRequired();
            HasMany(d => d.Revisions).WithRequired(r => r.Document);
            Property(d => d.DocumentNumberBase).IsRequired();
            HasRequired(d => d.Type);
            Ignore(d => d.DocumentNumber);
            Ignore(d => d.Classification);
            Ignore(d => d.Releasability);
            Ignore(d => d.RevisionNumber);
        }
    }
}
