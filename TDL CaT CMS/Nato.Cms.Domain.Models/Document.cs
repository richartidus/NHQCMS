using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents Documents
    /// </summary>
    public abstract class Document : DataStoreEntityBase
    {
        /// <summary>
        /// Private collection behind <see cref="Revisions"/>
        /// </summary>
        private readonly ICollection<Revision> m_revisions = new Collection<Revision>();

        /// <summary>
        /// EF constructor
        /// </summary>
        protected Document()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="originator">Originator of the document</param>
        /// <param name="type">Type of document</param>
        /// <param name="id">Id of the document</param>
        protected Document(
            string documentNumberBase,
            DocumentOwner originator,
            DocumentType type,
            int id = default(int))
            : base(id)
        {
            Originator = originator;
            Type = type;
            DocumentNumberBase = documentNumberBase;
        }

        /// <summary>
        /// Source of the document
        /// </summary>
        public virtual DocumentOwner Originator { get; private set; }

        /// <summary>
        /// Title of the document
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Identifying number for the document
        /// </summary>
        public string DocumentNumber
        {
            get
            {
                return GetPublishedRevisions().Any()
                    ? GetDocumentNumberForRevision(GetLatestRevision().RevisionNumber)
                    : GetDocumentNumberForRevision(0);
            }
        }

        /// <summary>
        /// Gets or sets the base part of the document number.
        /// </summary>
        public string DocumentNumberBase { get; protected set; }

        /// <summary>
        /// Revisions for this document
        /// </summary>
        public virtual ICollection<Revision> Revisions
        {
            get { return m_revisions; }
        }

        /// <summary>
        /// Current classification for the document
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
        /// Current Releasability of the document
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
        /// The type of document
        /// </summary>
        public virtual DocumentType Type { get; private set; }

        /// <summary>
        /// The permission required to view metadata of the document.
        /// </summary>
        public abstract Permission ViewPublishedMetadataPermission { get; }

        /// <summary>
        /// The permission required to create a new revision.
        /// </summary>
        public abstract Permission NewRevisionPermission { get; }

        /// <summary>
        /// The permission required to check out/in a draft revision.
        /// </summary>
        public abstract Permission CheckOutInDraftPermission { get; }

        /// <summary>
        /// The permission required to view draft documents.
        /// </summary>
        public abstract Permission ViewDraftPermission { get; }

        /// <summary>
        /// The permission required to view published revisions.
        /// </summary>
        public abstract Permission ViewPublishedRevisionPermission { get; }

        /// <summary>
        /// The permission required to request that a draft be published.
        /// </summary>
        public abstract Permission RequestPublishPermission { get; }

        /// <summary>
        /// The permission required to publish or reject a draft revision.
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
                    revision => revision.Status == RevisionStatus.Draft
                        || revision.Status == RevisionStatus.UnderCollaboration);
            }
        }

        /// <summary>
        /// Whether the document contains a revision in the draft status.
        /// True if only one draft exists, false otherwise.
        /// </summary>
        public bool HasDraft
        {
            get { return Draft != null; }
        }

        /// <summary>
        /// Current revision number of the document
        /// </summary>
        /// <remarks>Revision number could be for a draft</remarks>
        public int RevisionNumber
        {
            get { return Revisions.OrderByDescending(r => r.RevisionNumber).First().RevisionNumber; }
        }

        /// <summary>
        /// Checks if the document only contains drafts (no published revisions).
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
                        contentType = ChangeProposalContentType.CONTENT_TYPE_ID;
                        break;
                    case "Information Paper":
                        contentType = InformationPaperContentType.CONTENT_TYPE_ID;
                        break;
                    case "Working Paper":
                        contentType = WorkingPaperContentType.CONTENT_TYPE_ID;
                        break;
                    case "Comment Sheet":
                        contentType = CommentSheetContentType.CONTENT_TYPE_ID;
                        break;
                    case "Document":
                        contentType = DocumentPaperContentType.CONTENT_TYPE_ID;
                        break;
                    case "Presentation":
                        contentType = PresentationContentType.CONTENT_TYPE_ID;
                        break;
                    case "Note":
                        contentType = NoteDocumentContentType.CONTENT_TYPE_ID;
                        break;
                    default:
                        throw new NotImplementedException(
                            "The document's type does not have an associated SharePoint content type.");
                }

                return contentType;
            }
        }

        /// <summary>
        /// Group the document was submitted to
        /// </summary>
        /// <returns></returns>
        public abstract Group SubmittedTo();

        /// <summary>
        /// Returns the revisions of this document that are publicly available
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Revision> GetPublishedRevisions()
        {
            return Revisions.Where(r => r.Status == RevisionStatus.Approved);
        }

        /// <summary>
        /// Returns the document number of a given revision
        /// </summary>
        /// <param name="revisionNumber">Revision to get number for</param>
        /// <returns>Document number for that revision</returns>
        /// <exception cref="ArgumentException">Thrown if the document doesn't contain a revision matching that number</exception>
        public string DocumentNumberForRevision(int revisionNumber)
        {
            if (!ContainsRevision(revisionNumber))
            {
                throw new ArgumentException("revisionNumber");
            }

            return GetDocumentNumberForRevision(revisionNumber);
        }

        /// <summary>
        /// Checks whether a <see cref="User"/> can start a collaboration on the document.
        /// </summary>
        /// <param name="user">User to determine whether can start a collaboration on the document.</param>
        /// <returns>Boolean value as to whether the user can start a collaboration on the document.</returns>
        public abstract bool CanStartCollaborationOnDocument(User user);

        /// <summary>
        /// Gets the document number for a given revision from the class inheriting this
        /// </summary>
        /// <param name="revisionNumber">Revision number to get revision for</param>
        /// <returns></returns>
        protected abstract string GetDocumentNumberForRevision(int revisionNumber);

        /// <summary>
        /// Checks whether a revision with the supplied number exists
        /// </summary>
        /// <param name="revisionNumber">Revision number to check for</param>
        private bool ContainsRevision(int revisionNumber)
        {
            return Revisions.Any(r => r.RevisionNumber == revisionNumber);
        }

        /// <summary>
        /// Returns version of document
        /// </summary>
        /// <param name="revisionNumber"></param>
        /// <returns></returns>
        public Revision GetRevision(int revisionNumber)
        {
            return Revisions.FirstOrDefault(r => r.RevisionNumber == revisionNumber);
        }

        /// <summary>
        /// Used to find the latest published version of a Document for displaying in the Reference view.
        /// </summary>
        /// <returns></returns>
        public Revision GetLatestRevision()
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
        /// Return the latest created revision, either draft or published.
        /// </summary>
        /// <returns>The latest created revision, either draft or published</returns>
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
        /// Returns the unpublished revision for a document
        /// </summary>
        /// <returns>The unpublished revision</returns>
        /// <remarks>Returns null if no draft available</remarks>
        public Revision GetUnpublishedRevision()
        {
            return Revisions
                .FirstOrDefault(
                    r => r.Status == RevisionStatus.Draft
                         || r.Status == RevisionStatus.ApprovalPending
                         || r.Status == RevisionStatus.UnderCollaboration
                         || r.Status == RevisionStatus.UnderReview);
        }

        /// <summary>
        /// Query function which determines if there is a draft
        /// </summary>
        /// <returns></returns>
        protected bool HasDraftOrPending()
        {
            var drafts =
                Revisions.Count(r => r.Status == RevisionStatus.Draft || r.Status == RevisionStatus.ApprovalPending);
            return drafts > 0;
        }

        /// <summary>
        /// Checks if a user can work with draft documents.
        /// </summary>
        /// <param name="user">The user to check if they can work with drafts of this document.</param>
        /// <returns>True if the user can work with drafts of the document, false otherwise.</returns>
        public abstract bool UserCanWorkWithDrafts(User user);
    }
}
