using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class DocumentTypeMap : EntityTypeConfiguration<DocumentType>
    {
        public DocumentTypeMap()
        {
            ToTable("DocumentType");
            Property(type => type.Name).IsRequired();
            Property(type => type.IsDeprecated).IsRequired();
        }
    }
}
