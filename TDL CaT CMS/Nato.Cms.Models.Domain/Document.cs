using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Nato.Cms.Models.Domain.Exceptions;
using System;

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
        public abstract string DocumentNumber { get; }

        /// <summary>
        /// The base part of the document number that will not change
        /// </summary>
        public string DocumentNumberBase { get; private set; }
    
        /// <summary>
        /// Revisions for this document
        /// </summary>
        public virtual ICollection<Revision> Revisions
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
        protected Document(string documentNumberBase ,DocumentOwner originator,DocumentType type, int id = default(int))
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
        public IEnumerable<Revision> GetPublishedRevisions()
        {
            return Revisions.Where(r => r.Status == RevisionStatus.Approved);
        }

        /// <summary>
        /// Returns the revisions of this document that are publicly available for a given meeting.
        /// </summary>
        /// <param name="meeting">The Meeting object to return Documents for.</param>
        /// <returns></returns>
        public IEnumerable<Revision> GetPublishedRevisions(Meeting meeting)
        {
            return GetPublishedRevisions().Where(revision => revision.Meeting.Id == meeting.Id);
        }

        /// <summary>
        /// The group the document was submitted to
        /// </summary>
        /// <returns></returns>
        public Group SubmittedTo()
        {
            return Revisions.FirstOrDefault().Meeting.Group;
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
        public Revision GetLatestRevision()
        {
            Revision latestRevision = default(Revision);
            var publishedRevisions = GetPublishedRevisions();

            if (publishedRevisions.Any())
            {
                var latestRevisionNumber = publishedRevisions.Max(r => r.RevisionNumber);
                latestRevision =publishedRevisions.FirstOrDefault(r => r.RevisionNumber == latestRevisionNumber);
            }
            return latestRevision;
        }

        public Revision GetUnpublishedRevision()
        {
            return Revisions.FirstOrDefault(r => r.Status == RevisionStatus.Draft || r.Status == RevisionStatus.ApprovalPending || r.Status == RevisionStatus.UnderCollaboration);
        }

        protected bool HasDraft()
        {
            var drafts =
                Revisions.Count(r => r.Status == RevisionStatus.Draft || r.Status == RevisionStatus.ApprovalPending);
            return drafts > 0;
        }

        public Revision NewRevision(Meeting meetingRaisedAt, Classification classification, Releasability releasability)
        {
            CheckIsRevisable(meetingRaisedAt);
            var newRevisionNumber = Revisions.Any() ? Revisions.Count() : 0;
            var newRevision = new Revision(newRevisionNumber, meetingRaisedAt, classification, releasability);
            Revisions.Add(newRevision);

            return newRevision;
        }

        public void CheckIsRevisable(Meeting meetingToBeRaisedAt)
        {
            if (HasDraft())
            {
                throw new CannotReviseDocumentException("The document already has a document in the draft/pending process");
            }

            AdditionalNewRevisionChecks(meetingToBeRaisedAt);
        }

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
    }
}
