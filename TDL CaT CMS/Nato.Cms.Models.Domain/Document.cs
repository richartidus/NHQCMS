using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Nato.Cms.Models.Domain.Exceptions;
using System;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.SharePoint;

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
        private readonly ICollection<CapabilityTeamDocumentRevision> m_revisions = new Collection<CapabilityTeamDocumentRevision>();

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
                return GetPublishedRevisions().Any() ? GetDocumentNumberForRevision(GetLatestRevision().RevisionNumber) : GetDocumentNumberForRevision(0);
            }
        }

        /// <summary>
        /// The base part of the document number that will not change
        /// </summary>
        public string DocumentNumberBase { get; private set; }

        /// <summary>
        /// Revisions for this document
        /// </summary>
        public virtual ICollection<CapabilityTeamDocumentRevision> Revisions
        {
            get
            { return m_revisions; }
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
        protected Document(string documentNumberBase, DocumentOwner originator, DocumentType type, int id = default(int))
            : base(id)
        {
            Originator = originator;
            Type = type;
            DocumentNumberBase = documentNumberBase;
        }

        /// <summary>
        /// Returns the revisions of this document that are publicly available
        /// </summary>
        /// <returns></returns>
        public IEnumerable<CapabilityTeamDocumentRevision> GetPublishedRevisions()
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
                throw new ArgumentException("revisionNumber");
            return GetDocumentNumberForRevision(revisionNumber);
        }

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
        /// Returns the revisions of this document that are publicly available for a given meeting.
        /// </summary>
        /// <param name="meeting">The Meeting object to return Documents for.</param>
        /// <returns></returns>
        public IEnumerable<CapabilityTeamDocumentRevision> GetPublishedRevisions(Meeting meeting)
        {
            return GetPublishedRevisions().Where(revision => revision.Meeting.Id == meeting.Id);
        }

        /// <summary>
        /// The capability the document was submitted to
        /// </summary>
        /// <returns></returns>
        public CapabilityTeam SubmittedTo()
        {
            return Revisions.FirstOrDefault().Meeting.Group;
        }

        /// <summary>
        /// Returns version of document
        /// </summary>
        /// <param name="revisionNumber"></param>
        /// <returns></returns>
        public CapabilityTeamDocumentRevision GetRevision(int revisionNumber)
        {
            return Revisions.FirstOrDefault(r => r.RevisionNumber == revisionNumber);
        }

        /// <summary>
        /// Current revision number of the document
        /// </summary>
        /// <remarks>Revision number could be for a draft</remarks>
        public int RevisionNumber
        {
            get
            {
                return Revisions.OrderByDescending(r => r.RevisionNumber).First().RevisionNumber;
            }
        }

        /// <summary>
        /// Used to find the latest published version of a Document for displaying in the Reference view.
        /// </summary>
        /// <returns></returns>
        public CapabilityTeamDocumentRevision GetLatestRevision()
        {
            CapabilityTeamDocumentRevision latestRevision = default(CapabilityTeamDocumentRevision);
            var publishedRevisions = GetPublishedRevisions();

            if (publishedRevisions.Any())
            {
                var latestRevisionNumber = publishedRevisions.Max(r => r.RevisionNumber);
                latestRevision = publishedRevisions.FirstOrDefault(r => r.RevisionNumber == latestRevisionNumber);
            }
            return latestRevision;
        }

        /// <summary>
        /// Returns the unpublished revision for a document
        /// </summary>
        /// <returns>The unpublished revision</returns>
        /// <remarks>Returns null if no draft available</remarks>
        public CapabilityTeamDocumentRevision GetUnpublishedRevision()
        {
            return Revisions.FirstOrDefault(r => r.Status == RevisionStatus.Draft || r.Status == RevisionStatus.ApprovalPending || r.Status == RevisionStatus.UnderCollaboration);
        }

        /// <summary>
        /// Latest revision that was available at the time of the supplied meeting
        /// </summary>
        /// <param name="meeting">Meeting to check for</param>
        /// <returns>Result of query</returns>
        public CapabilityTeamDocumentRevision GetLatestRevisionAvailableAtMeeting(Meeting meeting)
        {
            var publishedRevisions = GetPublishedRevisions();
            return publishedRevisions.Where(r => r.ApprovedDate <= meeting.End).OrderByDescending(r => r.RevisionNumber).FirstOrDefault();
        }

        /// <summary>
        /// Query function which determines if there is a draft
        /// </summary>
        /// <returns></returns>
        protected bool HasDraft()
        {
            var drafts =
                Revisions.Count(r => r.Status == RevisionStatus.Draft || r.Status == RevisionStatus.ApprovalPending);
            return drafts > 0;
        }

        /// <summary>
        /// Factory method that creates a new revision of the document
        /// </summary>
        /// <param name="meetingRaisedAt">Meeting the revision is being raised at</param>
        /// <param name="classification">Classification of the revision</param>
        /// <param name="releasability">Releasability of the revision</param>
        /// <returns>New revision</returns>
        public CapabilityTeamDocumentRevision NewRevision(Meeting meetingRaisedAt, Classification classification, Releasability releasability)
        {
            CheckIsRevisable(meetingRaisedAt);
            var newRevisionNumber = Revisions.Any() ? Revisions.Count() : 0;
            var newRevision = new CapabilityTeamDocumentRevision(newRevisionNumber, meetingRaisedAt, classification, releasability, this);
            Revisions.Add(newRevision);

            return newRevision;
        }

        /// <summary>
        /// Check if the document can be revised
        /// </summary>
        /// <param name="meetingToBeRaisedAt">Meeting revision is to be raised at</param>
        public void CheckIsRevisable(Meeting meetingToBeRaisedAt)
        {
            if (HasDraft())
            {
                throw new CannotReviseDocumentException("The document already has a document in the draft/pending process");
            }

            AdditionalNewRevisionChecks(meetingToBeRaisedAt);
        }

        /// <summary>
        /// Additional checks that a derived class would need to make
        /// </summary>
        /// <param name="meetingToBeRaisedAt">Meeting revision is being raised at</param>
        protected abstract void AdditionalNewRevisionChecks(Meeting meetingToBeRaisedAt);

        /// <summary>
        /// Checks if a user can work with draft documents.
        /// </summary>
        /// <param name="user">The user to check if they can work with drafts of this document.</param>
        /// <returns>True if the user can work with drafts of the document, false otherwise.</returns>
        public bool UserCanWorkWithDrafts(User user)
        {
            return user.GetParticipatingEntity().Id == Originator.Id;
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
        public SharePointContentTypes SharePointContentType
        {
            get
            {
                var contentType = default(SharePointContentTypes);

                switch (Type.Name)
                {
                    case "Change Proposal":
                        contentType = SharePointContentTypes.CHANGE_PROPOSAL;
                        break;
                    case "Information Paper":
                        contentType = SharePointContentTypes.INFORMATION_PAPER;
                        break;
                    case "Working Paper":
                        contentType = SharePointContentTypes.WORKING_PAPER;
                        break;
                    case "Comment Sheet":
                        contentType = SharePointContentTypes.COMMENT_SHEET;
                        break;
                    case "Document":
                        contentType = SharePointContentTypes.DOCUMENT_PAPER;
                        break;
                    case "Presentation":
                        contentType = SharePointContentTypes.PRESENTATION;
                        break;
                    case "Note":
                        contentType = SharePointContentTypes.NOTE_DOCUMENT;
                        break;
                    default:
                        throw new NotImplementedException("The document's type does not have an associated SharePoint content type.");
                }

                return contentType;
            }
        }
    }
}
