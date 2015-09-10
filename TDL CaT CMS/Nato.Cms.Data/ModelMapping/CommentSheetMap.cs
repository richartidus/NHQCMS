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

            //Maps the ChangeProposal property to the proposal the comment sheet is for.
            HasOptional(commentSheet => commentSheet.ChangeProposal)
                .WithMany(changeProposal => changeProposal.CommentSheets);
        }
    }
}
