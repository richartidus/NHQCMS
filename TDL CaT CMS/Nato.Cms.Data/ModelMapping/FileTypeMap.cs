using Nato.Cms.Models.Domain;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    class FileTypeMap : EntityTypeConfiguration<FileType>
    {
        public FileTypeMap()
        {
            ToTable("FileType");
            HasKey(ft => ft.Id);
            Property(ft => ft.TypeName).IsRequired().HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }));
            Property(ft => ft.TemplateExtension).IsRequired().HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_TemplateExtension") { IsUnique = true }))
                .HasMaxLength(5);
            Property(ft => ft.FileExtension).IsRequired().HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_FileExtension") {IsUnique = true}))
                .HasMaxLength(5);
        }
    }
}
