using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.SharePoint.ContentTypes;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents Documents
    /// </summary>
    public abstract class Document : DataStoreEntityBase, IDocument
    {
        /// <summary>
        /// Private collection behind <see cref="Revisions"/>
        /// </summary>
        private readonly ICollection<Revision> _revisions = new Collection<Revision>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Document"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework purposes.</remarks>
        protected Document()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Document"/> class.
        /// </summary>
        /// <param name="documentNumberBase">Immutable part of the document number.</param>
        /// <param name="originator">Originator of the document.</param>
        /// <param name="group">Group of the document.</param>
        /// <param name="type">Type of document.</param>
        /// <param name="id">Id of the document.</param>
        protected Document(
            string documentNumberBase,
            DocumentOwner originator,
            Group group,
            DocumentType type,
            int id = default(int))
            : base(id)
        {
            Originator = originator;
            Type = type;
            Group = group;
            DocumentNumberBase = documentNumberBase;
        }

        /// <summary>
        /// Gets the source of the document
        /// </summary>
        public virtual DocumentOwner Originator { get; private set; }

        /// <summary>
        /// Gets or sets the title of the document
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the Group of the document.
        /// </summary>
        public virtual Group Group { get; protected set; }

        /// <summary>
        /// Gets or sets the Sequence Number of the document.
        /// </summary>
        /// <remarks>Nullable for documents types that don't use a sequence number.</remarks>
        public int? SequenceNumber { get; set; }

        /// <summary>
        /// Gets the <see cref="Document"/> number the latest <see cref="Revision"/>.
        /// </summary>
        public string DocumentNumber => GetPublishedRevisions().Any()
            ? RevisionDocumentNumber(GetLatestPublishedRevision().RevisionNumber)
            : RevisionDocumentNumber(0);

        /// <summary>
        /// Gets the <see cref="Document"/> name the latest <see cref="Revision"/>.
        /// </summary>
        public string DocumentName => GetPublishedRevisions().Any()
            ? RevisionDocumentName(GetLatestPublishedRevision().RevisionNumber)
            : RevisionDocumentName(0);

        /// <summary>
        /// Gets or sets the base part of the document number.
        /// </summary>
        public string DocumentNumberBase { get; set; }

        /// <summary>
        /// Gets the revisions for this document
        /// </summary>
        public virtual ICollection<Revision> Revisions
        {
            get { return _revisions; }
        }

        /// <summary>
        /// Gets the current classification for the document
        /// </summary>
        public Classification Classification
        {
            get
            {
                return Revisions.OrderByDescending(r => r.RevisionNumber)
                    .First().Classification;
            }
        }

        /// <summary>
        /// Gets the current Releasability of the document
        /// </summary>
        public Releasability Releasability
        {
            get
            {
                return Revisions.OrderByDescending(r => r.RevisionNumber)
                    .First().Releasability;
            }
        }

        /// <summary>
        /// Gets the <see cref="DocumentType"/> as a <see cref="PaperType"/>.
        /// </summary>
        public abstract PaperType PaperType { get; }

        /// <summary>
        /// Gets the type of document
        /// </summary>
        public virtual DocumentType Type { get; private set; }

        /// <summary>
        /// Gets the permission required to view metadata of the document.
        /// </summary>
        public abstract Permission ViewPublishedMetadataPermission { get; }

        /// <summary>
        /// Gets the permission required to create a new revision.
        /// </summary>
        public abstract Permission NewRevisionPermission { get; }

        /// <summary>
        /// Gets the permission required to check out/in a draft revision.
        /// </summary>
        public abstract Permission CheckOutInDraftPermission { get; }

        /// <summary>
        /// Gets the permission required to view draft documents.
        /// </summary>
        public abstract Permission ViewDraftPermission { get; }

        /// <summary>
        /// Gets the permission required to view published revisions.
        /// </summary>
        public abstract Permission ViewPublishedRevisionPermission { get; }

        /// <summary>
        /// Gets the permission required to request that a draft be published.
        /// </summary>
        public abstract Permission RequestPublishPermission { get; }

        /// <summary>
        /// Gets the permission required to publish or reject a draft revision.
        /// </summary>
        public abstract Permission PublishRejectPermission { get; }

        /// <summary>
        /// Gets the draft revision.
        /// Returns null if there isn't a single draft revision.
        /// </summary>
        public Revision Draft
        {
            get
            {
                return Revisions.SingleOrDefault(
                    revision => revision.Status.IsDraft());
            }
        }

        /// <summary>
        /// Gets a value indicating whether the document contains a revision in the draft status.
        /// True if only one draft exists, false otherwise.
        /// </summary>
        public bool HasDraft
        {
            get { return Draft != null; }
        }

        /// <summary>
        /// Gets the current revision number of the document
        /// </summary>
        /// <remarks>Revision number could be for a draft</remarks>
        public int RevisionNumber
        {
            get { return Revisions.OrderByDescending(r => r.RevisionNumber).First().RevisionNumber; }
        }

        /// <summary>
        /// Gets a value indicating whether the document only contains drafts (no published revisions).
        /// </summary>
        public bool OnlyContainsDrafts
        {
            get { return !GetPublishedRevisions().Any(); }
        }

        /// <summary>
        /// Gets the SharePoint Content Type for this type of document.
        /// </summary>
        public string SharePointContentTypeId
        {
            get
            {
                var contentType = default(string);

                switch (Type.Name)
                {
                    case "Change Proposal":
                        contentType = DocumentRevisionContentTypeIds.ChangeProposal;
                        break;
                    case "Information Paper":
                        contentType = DocumentRevisionContentTypeIds.InformationPaper;
                        break;
                    case "Working Paper":
                        contentType = DocumentRevisionContentTypeIds.WorkingPaper;
                        break;
                    case "Comment Sheet":
                        contentType = DocumentRevisionContentTypeIds.CommentSheet;
                        break;
                    case "Document":
                        contentType = DocumentRevisionContentTypeIds.DocumentPaper;
                        break;
                    case "Presentation":
                        contentType = DocumentRevisionContentTypeIds.Presentation;
                        break;
                    default:
                        throw new NotImplementedException(
                            "The document's type does not have an associated SharePoint content type.");
                }

                return contentType;
            }
        }

        /// <summary>
        /// Check if the document can be revised.
        /// </summary>
        public abstract void CheckIsRevisable();

        /// <summary>
        /// Returns the revisions of this document that are publicly available.
        /// </summary>
        /// <returns>The revisions of this document that are publicly available.</returns>
        public IEnumerable<Revision> GetPublishedRevisions()
        {
            return Revisions.Where(r => r.Status == RevisionStatus.Approved);
        }

        /// <summary>
        /// Returns the <see cref="Document"/> number of a given <see cref="Revision"/>.
        /// </summary>
        /// <param name="revisionNumber"><see cref="Revision"/> number to use.</param>
        /// <returns><see cref="Document"/> number of a given <see cref="Revision"/>.</returns>
        /// <exception cref="ArgumentException">Thrown if the <see cref="Document"/> doesn't contain a <see cref="Revision"/> matching that number.</exception>
        public string RevisionDocumentNumber(int revisionNumber)
        {
            if (ContainsRevision(revisionNumber) == false)
            {
                throw new ArgumentException(nameof(revisionNumber));
            }

            return GenerateRevisionDocumentNumber(revisionNumber);
        }

        /// <summary>
        /// Returns the <see cref="Document"/> name of a given <see cref="Revision"/>.
        /// </summary>
        /// <param name="revisionNumber"><see cref="Revision"/> number to use.</param>
        /// <returns><see cref="Document"/> name of a given <see cref="Revision"/>.</returns>
        /// <exception cref="ArgumentException">Thrown if the <see cref="Document"/> doesn't contain a <see cref="Revision"/> matching that number.</exception>
        public string RevisionDocumentName(int revisionNumber)
        {
            if (ContainsRevision(revisionNumber) == false)
            {
                throw new ArgumentException(nameof(revisionNumber));
            }

            return GenerateRevisionDocumentName(revisionNumber);
        }

        /// <summary>
        /// Checks whether a <see cref="User"/> can start a collaboration on the document.
        /// </summary>
        /// <param name="user">User to determine whether can start a collaboration on the document.</param>
        /// <returns>Boolean value as to whether the user can start a collaboration on the document.</returns>
        public abstract bool CanStartCollaborationOnDocument(User user);

        /// <summary>
        /// Returns version of document.
        /// </summary>
        /// <param name="revisionNumber">The number of the revision to return the version for.</param>
        /// <returns>Version of the document, depending on the revision number provided.</returns>
        public Revision GetRevision(int revisionNumber)
        {
            return Revisions.FirstOrDefault(r => r.RevisionNumber == revisionNumber);
        }

        /// <summary>
        /// Used to find the latest published version of a Document for displaying in the Reference view.
        /// </summary>
        /// <returns>The latest published revision of a document.</returns>
        public Revision GetLatestPublishedRevision()
        {
            Revision latestRevision = default(Revision);
            var publishedRevisions = GetPublishedRevisions();

            if (publishedRevisions.Any())
            {
                var latestRevisionNumber = publishedRevisions.Max(r => r.RevisionNumber);
                latestRevision = publishedRevisions.FirstOrDefault(r => r.RevisionNumber == latestRevisionNumber);
            }

            return latestRevision;
        }

        /// <summary>
        /// Used to find the original (first) published version of a Document.
        /// </summary>
        /// <returns>The first published revision of a document.</returns>
        public Revision GetOriginalPublishedRevision()
        {
            Revision originalRevision = default(Revision);
            var publishedRevisions = GetPublishedRevisions();

            if (publishedRevisions.Any())
            {
                var earliestRevisionNumber = publishedRevisions.Min(r => r.RevisionNumber);
                originalRevision = publishedRevisions.FirstOrDefault(r => r.RevisionNumber == earliestRevisionNumber);
            }

            return originalRevision;
        }

        /// <summary>
        /// Return the latest created revision, either draft or published.
        /// </summary>
        /// <returns>The latest created revision, either draft or published.</returns>
        public Revision GetLatestCreatedRevision()
        {
            Revision latestRevision = default(Revision);
            var revisions = new List<Revision>(GetPublishedRevisions());
            var unpublishedRevision = GetUnpublishedRevision();
            if (unpublishedRevision != null)
            {
                revisions.Add(unpublishedRevision);
            }

            if (revisions.Any())
            {
                var latestRevisionNumber = revisions.Max(r => r.RevisionNumber);
                latestRevision = revisions.FirstOrDefault(r => r.RevisionNumber == latestRevisionNumber);
            }

            return latestRevision;
        }

        /// <summary>
        /// Returns the unpublished revision for a document.
        /// </summary>
        /// <returns>The unpublished revision.</returns>
        /// <remarks>Returns null if no draft available.</remarks>
        public Revision GetUnpublishedRevision()
        {
            return Revisions
                .FirstOrDefault(
                    r => r.Status.IsDraft());
        }

        /// <summary>
        /// Checks if a user can work with draft documents.
        /// </summary>
        /// <param name="user">The user to check if they can work with drafts of this document.</param>
        /// <returns>True if the user can work with drafts of the document, false otherwise.</returns>
        public abstract bool UserCanWorkWithDrafts(User user);

        /// <summary>
        /// Query function which determines if there is a draft.
        /// </summary>
        /// <returns>A boolean value indicating whether there is a draft contained within the document's
        /// list of revisions.</returns>
        protected bool HasDraftOrPending()
        {
            var drafts =
                Revisions.Count(r => r.Status == RevisionStatus.Draft || r.Status == RevisionStatus.ApprovalPending);
            return drafts > 0;
        }

        /// <summary>
        /// Returns the <see cref="Document"/> number of a given <see cref="Revision"/>.
        /// </summary>
        /// <param name="revisionNumber"><see cref="Revision"/> number to use.</param>
        /// <returns><see cref="Document"/> number of a given <see cref="Revision"/>.</returns>
        protected abstract string GenerateRevisionDocumentNumber(int revisionNumber);

        /// <summary>
        /// Returns the <see cref="Document"/> name of a given <see cref="Revision"/>.
        /// </summary>
        /// <param name="revisionNumber"><see cref="Revision"/> number to use.</param>
        /// <returns><see cref="Document"/> name of a given <see cref="Revision"/>.</returns>
        protected abstract string GenerateRevisionDocumentName(int revisionNumber);

        /// <summary>
        /// Checks whether a revision with the supplied number exists.
        /// </summary>
        /// <param name="revisionNumber">Revision number to check for.</param>
        /// <returns>Boolean value indicating whether a revision with the supplied number exists.</returns>
        private bool ContainsRevision(int revisionNumber)
        {
            return Revisions.Any(r => r.RevisionNumber == revisionNumber);
        }
    }
}
