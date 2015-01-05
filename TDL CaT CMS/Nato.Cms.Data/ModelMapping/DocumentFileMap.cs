using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class DocumentFileMap:EntityTypeConfiguration<DocumentFile>
    {
        public DocumentFileMap()
        {
            ToTable("DocumentFile");
            HasKey(df => df.Id);
            Property(df => df.Name)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_Name") {IsUnique = true}))
                .HasMaxLength(400);
            Property(df => df.CurrentFileTypeId).IsRequired();
            Property(df => df.DLCPNumber).IsOptional();
            Property(df => df.AuthorId).IsOptional();
        }
    }
}
