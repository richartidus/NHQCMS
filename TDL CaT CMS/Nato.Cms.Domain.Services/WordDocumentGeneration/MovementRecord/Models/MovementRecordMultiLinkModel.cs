using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord.Models
{
    /// <summary>
    /// Represents a Multi Document <see cref="ChangeProposal"/> collection for display in the Movement Record.
    /// </summary>
    public class MovementRecordMultiLinkModel
    {
        /// <summary>
        /// Gets or sets the <see cref="MultiDocumentGroup"/> (group identifier).
        /// </summary>
        public MultiDocumentGroup MultiDocumentGroup { get; set; }

        /// <summary>
        /// Gets or sets <see cref="ChangeProposal"/>s in the collection.
        /// </summary>
        public List<MovementRecordChangeProposalModel> ChangeProposals { get; set; }
            = new List<MovementRecordChangeProposalModel>();

        /// <summary>
        /// Gets the latest published <see cref="CommentSheet"/>s <see cref="Revision"/> for the <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to lookup.</param>
        /// <returns>The latest published <see cref="CommentSheet"/>s <see cref="Revision"/> for the <see cref="Meeting"/>.</returns>
        public IEnumerable<Revision> CommentSheetsRevision(Meeting meeting)
        {
            // Get the group comment sheets revision.
            var commentSheetRevisions = MultiDocumentGroup.CommentSheets
                .Select(commentSheet => commentSheet.GetLatestRevisionAvailableAtMeeting(meeting))
                .Where(commentSheetRevision => commentSheetRevision != null)
                .ToList();

            // Add the comment sheets revision for the change proposals.
            commentSheetRevisions.AddRange(ChangeProposals.SelectMany(record => record.CommentSheetsRevision(meeting)));

            return commentSheetRevisions;
        }
    }
}
