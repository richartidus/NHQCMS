using Nato.Cms.Models.Domain;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    class DocumentTypeMap:EntityTypeConfiguration<DocumentType>
    {
        public DocumentTypeMap()
        {
            ToTable("DocumentType");
            HasKey(dt => dt.Id);
            Property(dt => dt.Name)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_Name") {IsUnique = true}))
                .HasMaxLength(250);
            Property(dt => dt.Abbreviation)
                .IsRequired()
                .HasColumnAnnotation("Index",
                    new IndexAnnotation(new IndexAttribute("unique_Abbreviation") {IsUnique = true}))
                .HasMaxLength(3);
            Property(dt => dt.FileTypeId).IsRequired();
            Property(dt => dt.DocNumberOrderId).IsRequired();
        }
    }
}
