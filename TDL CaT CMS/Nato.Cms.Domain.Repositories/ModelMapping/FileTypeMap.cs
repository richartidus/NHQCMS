using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class FileTypeMap : EntityTypeConfiguration<FileType>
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
