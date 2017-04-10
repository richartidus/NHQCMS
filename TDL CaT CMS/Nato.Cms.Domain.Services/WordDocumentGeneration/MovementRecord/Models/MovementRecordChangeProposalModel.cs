using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord.Models
{
    /// <summary>
    /// Represents the <see cref="ChangeProposal"/> to be shown in the <see cref="MovementRecordModel"/>.
    /// </summary>
    public class MovementRecordChangeProposalModel
    {
        /// <summary>
        /// Gets or sets the <see cref="ChangeProposal"/>.
        /// </summary>
        public ChangeProposal ChangeProposal { get; set; }

        /// <summary>
        /// Gets or sets the latest published <see cref="ChangeProposal"/> <see cref="Revision"/> for the <see cref="Meeting"/>.
        /// </summary>
        public Revision ChangeProposalRevision { get; set; }

        /// <summary>
        /// Gets or sets section at the last meeting.
        /// </summary>
        public string SectionAtLastMeeting { get; set; }

        /// <summary>
        /// Gets or sets last action date.
        /// </summary>
        public string LastActionDate { get; set; }

        /// <summary>
        /// Gets or sets online voting status.
        /// </summary>
        public string OnlineVotingStatus { get; set; }

        /// <summary>
        /// Gets or sets last movement in this meeting period.
        /// </summary>
        public string LastMovementInMeeting { get; set; }

        /// <summary>
        /// Gets the latest published <see cref="CommentSheet"/>s <see cref="Revision"/> for the <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to lookup.</param>
        /// <returns>The latest published <see cref="CommentSheet"/>s <see cref="Revision"/> for the <see cref="Meeting"/>.</returns>
        public IEnumerable<Revision> CommentSheetsRevision(Meeting meeting) => ChangeProposal.CommentSheets
            .Select(commentSheet => commentSheet.GetLatestRevisionAvailableAtMeeting(meeting))
            .Where(commentSheetRevision => commentSheetRevision != null);
    }
}
