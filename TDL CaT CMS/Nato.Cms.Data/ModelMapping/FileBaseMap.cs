using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class FileBaseMap:EntityTypeConfiguration<FileBase>
    {
        public FileBaseMap()
        {
            ToTable("FileBase");
            HasKey(f => f.Id);
            Property(f => f.Name).IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_fileName") {IsUnique = true}));
            Property(f => f.UploadedDate).IsRequired();
            Property(f => f.AcceptedDate).IsRequired();
            Property(f => f.AuthorId).IsRequired();
            Property(f => f.Status).IsRequired();
            Property(f => f.CurrentFileTypeId).IsRequired();
        }
    }
}
