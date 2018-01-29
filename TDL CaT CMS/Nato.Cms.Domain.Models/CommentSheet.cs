using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Comment sheet made against a change proposal or Multi Document group.
    /// </summary>
    public class CommentSheet : CapabilityTeamDocument
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CommentSheet"/> class.
        /// </summary>
        /// <param name="documentNumberBase">Immutable part of the document number</param>
        /// <param name="originator">Originator of the document</param>
        /// <param name="type">Type of document</param>
        /// <param name="group">Group of the document.</param>
        /// <param name="id">Id of the document</param>
        public CommentSheet(
            string documentNumberBase,
            DocumentOwner originator,
            CapabilityTeamDocumentType type,
            Group group,
            int id = default(int))
            : base(documentNumberBase, originator, type, group, id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommentSheet"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework purposes.</remarks>
        protected CommentSheet()
        {
        }

        /// <summary>
        /// Gets or sets the Change Proposal the Comment Sheet is for (if Single Document comment sheet).
        /// </summary>
        public virtual ChangeProposal ChangeProposal { get; set; }

        /// <summary>
        ///  Gets or sets the Change Proposal Group Base the Comment Sheet is for (if Multi Document comment sheet).
        /// </summary>
        public virtual ChangeProposalGroupBase ChangeProposalGroupBase { get; set; }

        /// <summary>
        /// Gets the <see cref="DocumentType"/> as a <see cref="PaperType"/>.
        /// </summary>
        public override PaperType PaperType => PaperType.CommentSheet;

        /// <summary>
        /// Gets the permission required to view the metadata of a comment sheet.
        /// </summary>
        public override Permission ViewPublishedMetadataPermission
        {
            get { return Permission.ChangeProposalCommentSheetViewMetadata; }
        }

        /// <summary>
        /// Gets the permission required to raise a new comment sheet revision.
        /// </summary>
        public override Permission NewRevisionPermission
        {
            get { return Permission.ChangeProposalCommentSheetNewRevision; }
        }

        /// <summary>
        /// Gets the permission required to check out/in a draft revision.
        /// </summary>
        public override Permission CheckOutInDraftPermission
        {
            get { return Permission.ChangeProposalCommentSheetCheckOutInDraft; }
        }

        /// <summary>
        /// Gets the permission required to view draft revisions.
        /// </summary>
        public override Permission ViewDraftPermission
        {
            get { return Permission.ChangeProposalCommentSheetViewDraft; }
        }

        /// <summary>
        /// Gets the permission required to view published revisions.
        /// </summary>
        public override Permission ViewPublishedRevisionPermission
        {
            get { return Permission.ChangeProposalCommentSheetViewPublished; }
        }

        /// <summary>
        /// Gets the permission required to request that a draft be published.
        /// </summary>
        public override Permission RequestPublishPermission
        {
            get { return Permission.ChangeProposalCommentSheetRequestPublish; }
        }

        /// <summary>
        /// Gets the permission required to publish or reject a draft revision.
        /// </summary>
        public override Permission PublishRejectPermission
        {
            get { return Permission.ChangeProposalCommentSheetPublishReject; }
        }

        /// <summary>
        /// Checks whether a <see cref="User"/> can start a collaboration on the document.
        /// </summary>
        /// <param name="user">User to determine whether can start a collaboration on the document.</param>
        /// <returns>Boolean value as to whether the user can start a collaboration on the document.</returns>
        public override bool CanStartCollaborationOnDocument(User user)
        {
            return Group.IsActive(user)
                && user.GetParticipatingEntity().Equals(Originator);
        }

        /// <summary>
        /// Conducts additional checks on whether a new revision of the comment sheet can be made
        /// </summary>
        /// <param name="meetingToBeRaisedAt">The meeting that the new revision is being raised at.</param>
        protected override void AdditionalNewRevisionChecks(Meeting meetingToBeRaisedAt)
        {
            // TODO: Additional checks required
        }

        /// <summary>
        /// Returns the <see cref="Document"/> number of a given <see cref="Revision"/>.
        /// </summary>
        /// <param name="revisionNumber"><see cref="Revision"/> number to use.</param>
        /// <returns><see cref="Document"/> number of a given <see cref="Revision"/>.</returns>
        protected override string GenerateRevisionDocumentNumber(int revisionNumber)
        {
            return revisionNumber > 0 ? $"{DocumentNumberBase}-R{revisionNumber}" : DocumentNumberBase;
        }

        /// <summary>
        /// Returns the <see cref="Document"/> name of a given <see cref="Revision"/>.
        /// </summary>
        /// <param name="revisionNumber"><see cref="Revision"/> number to use.</param>
        /// <returns><see cref="Document"/> name of a given <see cref="Revision"/>.</returns>
        protected override string GenerateRevisionDocumentName(int revisionNumber)
        {
            return revisionNumber > 0 ? $"{DocumentNumberBase}-R{revisionNumber}-{Title}" : $"{DocumentNumberBase}-{Title}";
        }
    }
}
