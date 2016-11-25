using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    public class CommentSheetMap : EntityTypeConfiguration<CommentSheet>
    {
        public CommentSheetMap()
        {
            ToTable(nameof(CommentSheet));

            HasKey(cs => cs.Id);

            // Maps the ChangeProposal property to the proposal the comment sheet is for.
            HasOptional(commentSheet => commentSheet.ChangeProposal)
                .WithMany(changeProposal => changeProposal.CommentSheets);

            // Maps the ChangeProposalGroupBase property to the proposal group the comment sheet is for.
            HasOptional(commentSheet => commentSheet.ChangeProposalGroupBase)
                .WithMany(changeProposalGroupBase => changeProposalGroupBase.CommentSheets);
        }
    }
}
