using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class DocumentTypeMap : EntityTypeConfiguration<DocumentType>
    {
        public DocumentTypeMap()
        {
            ToTable(nameof(DocumentType));

            Property(type => type.Name).IsRequired();
            Property(type => type.IsDeprecated).IsRequired();
        }
    }
}
