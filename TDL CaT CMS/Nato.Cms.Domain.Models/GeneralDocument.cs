using System;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a General Document within the CMS.
    /// </summary>
    public class GeneralDocument : Document
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocument"/> class.
        /// </summary>
        /// <param name="documentNumberBase">The number base of the document.</param>
        /// <param name="originator">Originator of document.</param>
        /// <param name="type">Type of document.</param>
        /// <param name="date">The date of the document.</param>
        /// <param name="group">The group for the document.</param>
        /// <param name="numberGenerationType">The type of number generation.</param>
        /// <param name="id">Database id of document.</param>
        public GeneralDocument(
            string documentNumberBase,
            DocumentOwner originator,
            DocumentType type,
            DateTimeOffset date,
            Group group,
            DocumentNumberGenerationType numberGenerationType,
            int id = default(int))
            : base(documentNumberBase, originator, group, type, id)
        {
            Date = date;
            DocumentNumberGenerationType = numberGenerationType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocument"/> class.
        /// </summary>
        /// /// <remarks>Parameterless constructor for EF lazy loading.</remarks>
        protected GeneralDocument()
            : base()
        {
        }

        /// <summary>
        /// Gets a value indicating the type of document number generation.
        /// </summary>
        public DocumentNumberGenerationType DocumentNumberGenerationType { get; private set; }

        /// <summary>
        /// Gets the <see cref="PaperType"/> for the document.
        /// </summary>
        public override PaperType PaperType => PaperType.GeneralDocument;

        /// <summary>
        /// Gets or sets the date of the document's creation.
        /// </summary>
        public DateTimeOffset Date { get; set; }

        /// <summary>
        /// Gets the permission required to view a documents metadata.
        /// </summary>
        public override Permission ViewPublishedMetadataPermission
        {
            get { return Permission.DocumentsViewMetadata; }
        }

        /// <summary>
        /// Gets the permission required to raise a new revision.
        /// </summary>
        public override Permission NewRevisionPermission
        {
            get { return Permission.DocumentsRaiseNewRevision; }
        }

        /// <summary>
        /// Gets the permission required to check out/in a draft revision.
        /// </summary>
        public override Permission CheckOutInDraftPermission
        {
            get { return Permission.DocumentsCheckOutInDraft; }
        }

        /// <summary>
        /// Gets the permission required to view draft revisions.
        /// </summary>
        public override Permission ViewDraftPermission
        {
            get { return Permission.DocumentsViewDraftDocuments; }
        }

        /// <summary>
        /// Gets the permission required to view published documents.
        /// </summary>
        public override Permission ViewPublishedRevisionPermission
        {
            get { return Permission.DocumentsViewPublishedDocuments; }
        }

        /// <summary>
        /// Gets the permission required to request a draft to be published.
        /// </summary>
        public override Permission RequestPublishPermission
        {
            get { return Permission.DocumentsRequestPublish; }
        }

        /// <summary>
        /// Gets the permission required to publish or reject draft documents.
        /// </summary>
        public override Permission PublishRejectPermission
        {
            get { return Permission.DocumentsPublishReject; }
        }

        /// <summary>
        /// Factory method that creates a new revision of the document
        /// </summary>
        /// <param name="classification">Classification of the revision</param>
        /// <param name="releasability">Releasability of the revision</param>
        /// <returns>New revision</returns>
        public Revision NewRevision(Classification classification, Releasability releasability)
        {
            var newRevisionNumber = Revisions.Any() ? Revisions.Count() : 0;
            var newRevision = new Revision(newRevisionNumber, classification, releasability, this);
            Revisions.Add(newRevision);

            return newRevision;
        }

        /// <summary>
        /// Determine the that the document is revisable.
        /// </summary>
        public override void CheckIsRevisable()
        {
            if (HasDraftOrPending())
            {
                throw new CannotReviseDocumentException(
                    "The document already has a document in the draft/pending process");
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
        /// Returns a value indicating whether the provided <see cref="User"/> can work with drafts.
        /// </summary>
        /// <param name="user">User to validate.</param>
        /// <returns>Boolean value indicating whether the provdied <see cref="User"/> can work with drafts.</returns>
        public override bool UserCanWorkWithDrafts(User user)
        {
            return user.GetParticipatingEntity().Id == Originator.Id;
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
            var documentNumber = GenerateRevisionDocumentNumber(revisionNumber);

            if (DocumentNumberGenerationType == DocumentNumberGenerationType.Generated)
            {
                // Append the title.
                documentNumber = $"{documentNumber}-{Title}";
            }

            return documentNumber;
        }
    }
}
