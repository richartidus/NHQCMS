using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Base class from which change proposal document groups can inherit from
    /// </summary>
    public abstract class ChangeProposalGroupBase : DataStoreEntityBase
    {
        private ICollection<ChangeProposal> m_changeProposals = new Collection<ChangeProposal>();

        private ICollection<CommentSheet> m_commentSheets = new Collection<CommentSheet>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalGroupBase"/> class.
        /// </summary>
        /// <remarks>Entity Framework constructor.</remarks>
        protected ChangeProposalGroupBase()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalGroupBase"/> class.
        /// </summary>
        /// <param name="group">Group the number belongs to</param>
        /// <param name="number">Number of group</param>
        protected ChangeProposalGroupBase(Group group, int number)
        {
            Number = number;
            Group = group;
        }

        /// <summary>
        /// Unique Number of the document group
        /// </summary>
        public int Number { get; private set; }

        /// <summary>
        /// Gets the prefix used for documents that belong to this document group.
        /// </summary>
        public string DocumentNumberPrefix
        {
            get { return string.Format("{0}-MD{1}", Group.DocumentPrefix, Number); }
        }

        /// <summary>
        /// Group that owns the group
        /// </summary>
        public virtual Group Group { get; private set; }

        /// <summary>
        /// Change proposals in group
        /// </summary>
        public virtual ICollection<ChangeProposal> ChangeProposals
        {
            get { return m_changeProposals; }
            private set { m_changeProposals = value; }
        }

        /// <summary>
        /// Comments made against whole group of documents
        /// </summary>
        public virtual ICollection<CommentSheet> CommentSheets
        {
            get { return m_commentSheets; }
            private set { m_commentSheets = value; }
        }

        /// <summary>
        /// List of Configuration Items that are a part of this document group.
        /// </summary>
        public IEnumerable<ConfigurationItem> ConfigurationItems
        {
            get { return ChangeProposals.Select(changeProposal => changeProposal.ConfigurationItem); }
        }

        /// <summary>
        /// Gets the title of the Change Proposal with the highest number.
        /// </summary>
        public string LatestTitle
        {
            get
            {
                var latestCp = ChangeProposals.OrderByDescending(proposal => proposal.SequenceNumber).FirstOrDefault();
                return latestCp == null ? string.Empty : latestCp.Title;
            }
        }

        /// <summary>
        /// Raises a new comment sheet revision. Creates the comment sheet if necessary.
        /// </summary>
        /// <param name="documentOwner">The owner of the comment sheet.</param>
        /// <param name="meeting">The meeting the comment sheet is being raised at.</param>
        /// <param name="classification">The classification of the new comment sheet.</param>
        /// <param name="releasability">The releasability of the new comment sheet.</param>
        /// <param name="documentType">The document type (should always be a comment sheet).</param>
        /// <returns>The created comment sheet revision.</returns>
        public Revision RaiseCommentSheet(
            DocumentOwner documentOwner,
            Meeting meeting,
            Classification classification,
            Releasability releasability,
            CapabilityTeamDocumentType documentType)
        {
            var latestCommentSheet = GetLatestCommentSheet(documentOwner, meeting);
            if (latestCommentSheet == null)
            {
                latestCommentSheet = new CommentSheet(
                    GetNewCommentSheetNumber(documentOwner, meeting),
                    documentOwner,
                    documentType,
                    Group)
                {
                    Title = LatestTitle
                };
                CommentSheets.Add(latestCommentSheet);
            }

            var newRevision = latestCommentSheet.NewRevision(meeting, classification, releasability);
            return newRevision;
        }

        /// <summary>
        /// Gets the latest comment sheet for the passed owner, meeting and Change Proposal revision.
        /// </summary>
        /// <param name="documentOwner">The originator of the comment sheet.</param>
        /// <param name="meeting">The meeting the comment sheet was raised at.</param>
        /// <returns>The latest published comment sheet for the change proposal and passed parameters.</returns>
        public CommentSheet GetLatestCommentSheet(DocumentOwner documentOwner, Meeting meeting)
        {
            var documentOwnerCommentSheets = CommentSheets
                .Where(
                    commentSheet =>
                        commentSheet.Originator.Id == documentOwner.Id
                        &&
                        ((commentSheet.GetLatestPublishedRevision() != null &&
                          commentSheet.GetLatestPublishedRevision().Meeting.Id == meeting.Id)
                         ||
                         (commentSheet.GetUnpublishedRevision() != null &&
                          commentSheet.GetUnpublishedRevision().Meeting.Id == meeting.Id))
                        && commentSheet.DocumentNumber.Contains(DocumentNumberPrefix));

            return documentOwnerCommentSheets.FirstOrDefault();
        }

        /// <summary>
        /// Generates the document number for a new comment sheet (not a comment sheet revision).
        /// </summary>
        /// <param name="originator">The owner raising the comment sheet.</param>
        /// <param name="meetingRaisedAt">The meeting the comment sheet is being raised at.</param>
        /// <returns>New comment sheet number for the current published revision of the Change Proposal.</returns>
        private string GetNewCommentSheetNumber(DocumentOwner originator, Meeting meetingRaisedAt)
        {
            var commentSheetNumber = string.Format(
                "{0}-{1}-C-M{2}",
                DocumentNumberPrefix,
                originator.Abbreviation,
                meetingRaisedAt.Number);

            return commentSheetNumber;
        }
    }
}
