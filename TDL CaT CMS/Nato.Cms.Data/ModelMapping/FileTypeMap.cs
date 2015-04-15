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

            Property(fileType => fileType.Description).IsRequired();
            Property(fileType => fileType.Extension).IsRequired();
            Property(fileType => fileType.ContentType).IsRequired();
        }
    }
}
