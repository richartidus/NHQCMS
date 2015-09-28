using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Comment sheet made against a change proposal or multi document group
    /// </summary>
    public class CommentSheet : Document
    {
     
        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected CommentSheet() { }

        /// <summary>
        /// The Change Proposal the Comment Sheet is for (if single-link comment sheet).
        /// </summary>
        public virtual ChangeProposal ChangeProposal { get; set; }

        /// <summary>
        /// The Change Proposal Group Base the Comment Sheet is for (if multi-document comment sheet).
        /// </summary>
        public virtual ChangeProposalGroupBase ChangeProposalGroupBase { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>        
        public CommentSheet(string documentNumberBase, DocumentOwner originator, CapabilityTeamDocumentType type, int id = default(int))
            : base(documentNumberBase, originator, type, id)
        {
      
        }

        /// <summary>
        /// Conducts additional checks on whether a new revision of the comment sheet can be made
        /// </summary>
        /// <param name="meetingToBeRaisedAt"></param>
        protected override void AdditionalNewRevisionChecks(Meeting meetingToBeRaisedAt)
        {
            //TODO: Additional checks required
        }

        /// <summary>
        /// The permission required to view the metadata of a published comment sheet.
        /// </summary>
        public override Permission ViewPublishedMetadataPermission
        {
            get { return Permission.ChangeProposalCommentSheetViewPublishedMetadata; }
        }

        /// <summary>
        /// Permission required to view metadata of draft comment sheet revisions.
        /// </summary>
        public override Permission ViewDraftMetadataPermission
        {
            get { return Permission.ChangeProposalCommentSheetViewDraftMetadata; }
        }

        /// <summary>
        /// Permission required to raise a new comment sheet revision.
        /// </summary>
        public override Permission NewRevisionPermission
        {
            get { return Permission.ChangeProposalCommentSheetNewRevision; }
        }

        /// <summary>
        /// The permission required to check out/in a draft revision.
        /// </summary>
        public override Permission CheckOutInDraftPermission
        {
            get { return Permission.ChangeProposalCommentSheetCheckOutInDraft; }
        }

        /// <summary>
        /// Permission required to view draft revisions.
        /// </summary>
        public override Permission ViewDraftPermission
        {
            get { return Permission.ChangeProposalCommentSheetViewDraft; }
        }

        /// <summary>
        /// Permission required to view published revisions.
        /// </summary>
        public override Permission ViewPublishedRevisionPermission
        {
            get { return Permission.ChangeProposalCommentSheetViewPublished; }
        }

        /// <summary>
        /// Permission required to request that a draft be published.
        /// </summary>
        public override Permission RequestPublishPermission
        {
            get { return Permission.ChangeProposalCommentSheetRequestPublish; }
        }

        /// <summary>
        /// Permission required to publish or reject a draft revision.
        /// </summary>
        public override Permission PublishRejectPermission
        {
            get { return Permission.ChangeProposalCommentSheetPublishReject; }
        }

        /// <summary>
        /// Gets document number of comment sheet for a specified revision
        /// </summary>
        /// <param name="revisionNumber">Revision number</param>
        /// <returns>Document number</returns>
        protected override string GetDocumentNumberForRevision(int revisionNumber)
        {
            var documentNumber= DocumentNumberBase;
            if (revisionNumber > 0)
            {
                documentNumber = string.Format("{0}-R{1}", documentNumber, revisionNumber);
            }
            
            return documentNumber;
        }
    }
}
