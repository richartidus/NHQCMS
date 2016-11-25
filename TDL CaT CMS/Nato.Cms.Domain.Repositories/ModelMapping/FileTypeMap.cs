using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class FileTypeMap : EntityTypeConfiguration<FileType>
    {
        public FileTypeMap()
        {
            ToTable(nameof(FileType));

            HasKey(ft => ft.Id);

            Property(fileType => fileType.Description).IsRequired();
            Property(fileType => fileType.Extension).IsRequired();
            Property(fileType => fileType.ContentType).IsRequired();
        }
    }
}
