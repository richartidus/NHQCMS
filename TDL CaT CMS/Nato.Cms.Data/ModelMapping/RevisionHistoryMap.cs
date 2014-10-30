using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    public class RevisionHistoryMap:EntityTypeConfiguration<RevisionHistory>
    {
        public RevisionHistoryMap()
        {
            ToTable("RevisionHistory");
            HasKey(rh => rh.Id);
            Property(rh => rh.MeetingId).IsRequired();
            Property(rh => rh.OriginalDocumentId).IsRequired();
            Property(rh => rh.ThisDocumentId).IsRequired();
            Property(rh => rh.Revision).IsRequired();
            Property(rh => rh.RevisionDate).IsRequired();
        }
    }
}
