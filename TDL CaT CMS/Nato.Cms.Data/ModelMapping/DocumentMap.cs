using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class DocumentMap:EntityTypeConfiguration<Document>
    {
        public DocumentMap()
        {
            ToTable("Document");
            HasKey(d => d.Id);
            Property(d => d.DocumentTypeId).IsRequired();
            Property(d => d.OriginatorId).IsRequired();
        }
    }
}
