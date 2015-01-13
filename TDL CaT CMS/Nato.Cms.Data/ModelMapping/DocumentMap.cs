using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class DocumentMap:EntityTypeConfiguration<Document>
    {
        public DocumentMap()
        {
            ToTable("DocumentFile");
            HasKey(d => d.Id);
            Property(d => d.DocTypeId).IsRequired();
            Property(d => d.NationId).IsRequired();
        }
    }
}
