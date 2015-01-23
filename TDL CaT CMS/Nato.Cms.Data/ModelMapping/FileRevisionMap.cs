using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class FileRevisionMap:EntityTypeConfiguration<FileRevision>
    {
        public FileRevisionMap()
        {
            ToTable("FileRevision");
            HasKey(fr => fr.Id);
            Property(fr => fr.Title).IsRequired();
            Property(fr => fr.ClassificationId).IsRequired();
            Property(fr => fr.ReleasabilityId).IsRequired();
            Property(fr => fr.RevisionNumber).IsRequired();
            Property(fr => fr.MeetingId).IsRequired();
            Property(fr => fr.DocumentId).IsRequired();
        }
    }
}
