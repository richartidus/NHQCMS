using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// A proposed change to a configuration item
    /// </summary>
    public class ChangeProposal : CapabilityTeamDocument
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposal"/> class.
        /// </summary>
        /// <param name="longNumber">The long number of the document.</param>
        /// <param name="originator">The originator of the document.</param>
        /// <param name="configurationItem">The configuration item for the document.</param>
        /// <param name="sequenceNumber">The sequence number of the document.</param>
        /// <param name="type">The type of the document.</param>
        /// <param name="group">The group of the document.</param>
        /// <param name="id">The Id of the document.</param>
        public ChangeProposal(
            string longNumber,
            DocumentOwner originator,
            ConfigurationItem configurationItem,
            int sequenceNumber,
            CapabilityTeamDocumentType type,
            Group group,
            int id = default(int))
            : base(longNumber, originator, type, group, id)
        {
            ConfigurationItem = configurationItem;
            SequenceNumber = sequenceNumber;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposal"/> class.
        /// </summary>
        protected ChangeProposal()
        {
        }

        /// <summary>
        /// Legacy way of accessing the sequence number of a change proposal.
        /// Use <see cref="Document.SequenceNumber"/> instead.
        /// </summary>
        /// <remarks>
        /// TODO: Remove this once REACH has migrated the data from this property to <see cref="Document.SequenceNumber"/>.
        /// </remarks>
        [Obsolete("Replaced by Document.SequenceNumber.")]
        public int Number { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the change proposel is mandatory for implementation by National and NATO systems
        /// </summary>
        public bool CoordinatedImplementationRequired { get; set; }

        /// <summary>
        /// Gets or sets when the proposed change would need to be implemented by
        /// </summary>
        public DateTime? NatoEffectiveDate { get; set; }

        /// <summary>
        /// Gets or sets the national code.
        /// </summary>
        public string NationalCode { get; set; }

        /// <summary>
        /// Gets or sets the edition of the configuration item being targeted
        /// </summary>
        public virtual ConfigurationItemEdition TargetEdition { get; set; }

        /// <summary>
        /// Gets the configuration item the change proposal is being raised against
        /// </summary>
        public virtual ConfigurationItem ConfigurationItem { get; private set; }

        /// <summary>
        /// Gets or sets the edition of the configuration item the change proposal was added into
        /// </summary>
        public virtual ConfigurationItemEdition EditionIncorporatedIn { get; set; }

        /// <summary>
        /// Gets the comment made against the change proposal
        /// </summary>
        public virtual ICollection<CommentSheet> CommentSheets { get; private set; } = new List<CommentSheet>();

        /// <summary>
        /// Gets or sets the group this change proposal is in
        /// </summary>
        public virtual ChangeProposalGroupBase ChangeProposalGroup { get; set; }

        /// <summary>
        /// Gets a value indicating whether the change proposal is part of a Multi Document group
        /// </summary>
        public bool IsMultiDocumentChangeProposal
        {
            get { return ChangeProposalGroup is MultiDocumentGroup; }
        }

        /// <summary>
        /// Gets the movements of this change proposal
        /// </summary>
        public virtual ICollection<Movement> Movements { get; private set; } = new List<Movement>();

        /// <summary>
        /// Gets the <see cref="DocumentType"/> as a <see cref="PaperType"/>.
        /// </summary>
        public override PaperType PaperType => PaperType.ChangeProposal;

        /// <summary>
        /// Gets the permission a user must have to view a change proposals metadata.
        /// </summary>
        public override Permission ViewPublishedMetadataPermission
        {
            get { return Permission.ChangeProposalViewMetadata; }
        }

        /// <summary>
        /// Gets the permission required to raise a new change proposal revision.
        /// </summary>
        public override Permission NewRevisionPermission
        {
            get { return Permission.ChangeProposalNewRevision; }
        }

        /// <summary>
        /// Gets the permission required to check out/in a draft revision.
        /// </summary>
        public override Permission CheckOutInDraftPermission
        {
            get { return Permission.ChangeProposalCheckOutInDraft; }
        }

        /// <summary>
        /// Gets the permission required to view draft revisions.
        /// </summary>
        public override Permission ViewDraftPermission
        {
            get { return Permission.ChangeProposalViewDraft; }
        }

        /// <summary>
        /// Gets the permission required to view published revisions.
        /// </summary>
        public override Permission ViewPublishedRevisionPermission
        {
            get { return Permission.ChangeProposalViewPublished; }
        }

        /// <summary>
        /// Gets the permission required to request that a document be published.
        /// </summary>
        public override Permission RequestPublishPermission
        {
            get { return Permission.ChangeProposalRequestPublish; }
        }

        /// <summary>
        /// Gets the permission required to publish or reject a draft revision.
        /// </summary>
        public override Permission PublishRejectPermission
        {
            get { return Permission.ChangeProposalPublishReject; }
        }

        /// <summary>
        /// Current section change proposal.
        /// </summary>
        /// <returns>The current section for the change proposal.</returns>
        public Section CurrentSection()
        {
            var nonArchivedSectionMovements =
                Movements.Where(m => m.Archived == false)
                    .OrderByDescending(m => m.MovedTime)
                    .ThenByDescending(m => m.Section.MovementOrder)
                    .Select(m => m.Section);

            return nonArchivedSectionMovements.FirstOrDefault();
        }

        /// <summary>
        /// Gets the latest comment sheet for the passed owner, meeting and Change Proposal revision.
        /// </summary>
        /// <param name="documentOwner">The originator of the comment sheet.</param>
        /// <param name="meeting">The meeting the comment sheet was raised at.</param>
        /// <param name="changeProposalRevision">The Change Proposal revision the comment sheet is for.</param>
        /// <returns>The latest published comment sheet for the change proposal and passed parameters.</returns>
        public CommentSheet GetLatestCommentSheet(
            DocumentOwner documentOwner,
            Meeting meeting,
            Revision changeProposalRevision)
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
                        && commentSheet.DocumentNumber.Contains(changeProposalRevision.DocumentNumber));

            return documentOwnerCommentSheets.FirstOrDefault();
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
            var currentPublishedRevision = GetLatestPublishedRevision();
            if (currentPublishedRevision == null)
            {
                throw new CannotCommentOnDraftException(
                    "Cannot comment on a Change Proposal that has no published revisions.");
            }

            var latestCommentSheet = GetLatestCommentSheet(documentOwner, meeting, currentPublishedRevision);
            if (latestCommentSheet == null)
            {
                latestCommentSheet = new CommentSheet(
                    GetNewCommentSheetNumber(documentOwner, meeting),
                    documentOwner,
                    documentType,
                    Group)
                {
                    Title = Title
                };
                CommentSheets.Add(latestCommentSheet);
            }

            var newRevision = latestCommentSheet.NewRevision(meeting, classification, releasability);
            return newRevision;
        }

        /// <summary>
        /// Convert the document into a Multi Document document.
        /// </summary>
        /// <param name="changeProposalGroup">Multi Document group to attach the document to.</param>
        /// <param name="documentNumberBase">Document number to change base document with.</param>
        public void ConvertToMultiLinkDocument(ChangeProposalGroupBase changeProposalGroup, string documentNumberBase)
        {
            if (changeProposalGroup == null)
            {
                throw new ArgumentNullException(nameof(changeProposalGroup), "Multi Document Group cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(documentNumberBase))
            {
                throw new ArgumentException("Document number cannot be empty or whitespace.", nameof(documentNumberBase));
            }

            ChangeProposalGroup = changeProposalGroup;

            DocumentNumberBase = documentNumberBase;
        }

        /// <summary>
        /// Change the Document's <see cref="ConfigurationItem"/> and corresponding
        /// <see cref="Document.DocumentNumber"/>.
        /// </summary>
        /// <param name="configurationItem">Configuration i</param>
        /// <param name="documentNumber">Document number to change.</param>
        /// <param name="changeProposalNumber">Change Proposal number to change.</param>
        /// <remarks>
        /// Can only change the <see cref="Document.DocumentNumber"/>If it contains a single draft <see cref="Revision"/>,
        /// and the <see cref="ConfigurationItem"/> has been changed.</remarks>
        public void ChangeConfigurationItem(ConfigurationItem configurationItem, string documentNumber, int changeProposalNumber)
        {
            if (configurationItem == null)
            {
                throw new ArgumentException("Configuration Item cannot be null.", nameof(configurationItem));
            }

            if (string.IsNullOrWhiteSpace(documentNumber))
            {
                throw new ArgumentException("Document number cannot be empty or null.", nameof(documentNumber));
            }

            if (Revisions.Count == 1 && Revisions.First().Status == RevisionStatus.Draft)
            {
                DocumentNumberBase = documentNumber;
                ConfigurationItem = configurationItem;
                SequenceNumber = changeProposalNumber;
            }
            else
            {
                throw new CannotChangeDocumentNumberException("Change Proposal must contain a single draft Revision.");
            }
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
        /// Returns the <see cref="Document"/> number of a given <see cref="Revision"/>.
        /// </summary>
        /// <param name="revisionNumber"><see cref="Revision"/> number to use.</param>
        /// <returns><see cref="Document"/> number of a given <see cref="Revision"/>.</returns>
        protected override string GenerateRevisionDocumentNumber(int revisionNumber)
        {
            return $"{DocumentNumberBase}-R{revisionNumber}";
        }

        /// <summary>
        /// Returns the <see cref="Document"/> name of a given <see cref="Revision"/>.
        /// </summary>
        /// <param name="revisionNumber"><see cref="Revision"/> number to use.</param>
        /// <returns><see cref="Document"/> name of a given <see cref="Revision"/>.</returns>
        protected override string GenerateRevisionDocumentName(int revisionNumber)
        {
            return $"{DocumentNumberBase}-R{revisionNumber}";
        }

        /// <summary>
        /// Conducts additional checks on whether a document can be revised
        /// </summary>
        /// <param name="meetingToBeRaisedAt">Meeting revision would be raised at</param>
        protected override void AdditionalNewRevisionChecks(Meeting meetingToBeRaisedAt)
        {
            // TODO: Check in correct section
        }

        /// <summary>
        /// Generates the document number for a new comment sheet (not a comment sheet revision).
        /// </summary>
        /// <param name="originator">The owner raising the comment sheet.</param>
        /// <param name="meetingRaisedAt">The meeting the comment sheet is being raised at.</param>
        /// <returns>New comment sheet number for the current published revision of the Change Proposal.</returns>
        private string GetNewCommentSheetNumber(DocumentOwner originator, Meeting meetingRaisedAt)
        {
            return $"{GetLatestPublishedRevision().DocumentNumber}-{originator.Abbreviation}-C-M{meetingRaisedAt.Number}";
        }
    }
}
