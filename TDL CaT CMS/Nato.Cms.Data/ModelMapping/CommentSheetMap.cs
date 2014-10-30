using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    public class CommentSheetMap:EntityTypeConfiguration<CommentSheet>
    {
        public CommentSheetMap()
        {
            ToTable("CommentSheet");
            HasKey(cs => cs.Id);
            Property(cs => cs.MeetingId).IsRequired();
            Property(cs => cs.NationId).IsRequired();
            Property(cs => cs.ChangePropId).IsRequired();
            Property(cs => cs.DocId).IsRequired();
            Property(cs => cs.Status).IsRequired();
            Property(cs => cs.AcceptedDate).IsRequired();
        }
    }
}
