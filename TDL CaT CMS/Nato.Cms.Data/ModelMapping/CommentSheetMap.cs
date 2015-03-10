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
            HasRequired(cs => cs.ChangeProposal);
           
        }
    }
}
