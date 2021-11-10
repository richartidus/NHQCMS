using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Subtype of document which is only raised and submitted at the Capability team level.
    /// </summary>
    public abstract class CapabilityTeamDocument : Document
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilityTeamDocument"/> class.
        /// </summary>
        protected CapabilityTeamDocument()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilityTeamDocument"/> class.
        /// </summary>
        /// <param name="documentNumberBase">The document number base.</param>
        /// <param name="originator">Originator of the document.</param>
        /// <param name="type">Type of document.</param>
        /// <param name="group">Group of document.</param>
        /// <param name="id">Id of the document.</param>
        protected CapabilityTeamDocument(
            string documentNumberBase,
            DocumentOwner originator,
            DocumentType type,
            Group group,
            int id = default(int))
            : base(documentNumberBase, originator, group, type, id)
        {
        }

        /// <summary>
        /// Returns the revisions of this document that are publicly available for a given meeting.
        /// </summary>
        /// <param name="meeting">The Meeting object to return Documents for.</param>
        /// <returns>The revisions of the document that public.</returns>
        public IEnumerable<Revision> GetPublishedRevisions(Meeting meeting)
        {
            return GetPublishedRevisions().Where(revision => revision.Meeting.Id == meeting.Id);
        }

        /// <summary>
        /// Latest revision that was available at the time of the supplied meeting
        /// </summary>
        /// <param name="meeting">Meeting to check for</param>
        /// <returns>Result of query</returns>
        public Revision GetLatestRevisionAvailableAtMeeting(Meeting meeting)
        {
            var publishedRevisions = GetPublishedRevisions();
            return
                publishedRevisions.Where(r => r.ApprovedDate <= meeting.End)
                    .OrderByDescending(r => r.RevisionNumber)
                    .FirstOrDefault();
        }

        /// <summary>
        /// Factory method that creates a new revision of the document
        /// </summary>
        /// <param name="meetingRaisedAt">Meeting the revision is being raised at</param>
        /// <param name="classification">Classification of the revision</param>
        /// <param name="releasability">Releasability of the revision</param>
        /// <returns>New revision</returns>
        public Revision NewRevision(Meeting meetingRaisedAt, Classification classification, Releasability releasability)
        {
            CheckIsRevisable(meetingRaisedAt);
            var newRevisionNumber = Revisions.Any() ? Revisions.Count() : 0;
            var newRevision = new Revision(newRevisionNumber, meetingRaisedAt, classification, releasability, this);
            Revisions.Add(newRevision);

            return newRevision;
        }

        /// <summary>
        /// Factory method that creates a new revision of the document
        /// </summary>
        /// <param name="meetingRaisedAt">Meeting the revision is being raised at</param>
        /// <param name="classification">Classification of the revision</param>
        /// <param name="releasability">Releasability of the revision</param>
        /// <param name="title">Title of the revision</param>
        /// <returns>New revision</returns>
        public Revision NewRevision(Meeting meetingRaisedAt, Classification classification, Releasability releasability, string title)
        {
            CheckIsRevisable(meetingRaisedAt);
            var newRevisionNumber = Revisions.Any() ? Revisions.Count() : 0;
            var newRevision = new Revision(newRevisionNumber, meetingRaisedAt, classification, releasability, this, title);
            Revisions.Add(newRevision);

            return newRevision;
        }

        /// <summary>
        /// Check if the document can be revised
        /// </summary>
        /// <param name="meetingToBeRaisedAt">Meeting the revision is being raised at</param>
        public void CheckIsRevisable(Meeting meetingToBeRaisedAt)
        {
            if (HasDraftOrPending())
            {
                throw new CannotReviseDocumentException(
                    "The document already has a document in the draft/pending process");
            }

            AdditionalNewRevisionChecks(meetingToBeRaisedAt);
        }

        /// <summary>
        /// Check if the document can be revised
        /// </summary>
        public override void CheckIsRevisable()
        {
            CheckIsRevisable(Group.CurrentMeeting);
        }

        /// <summary>
        /// Checks if a user can work with draft documents.
        /// </summary>
        /// <param name="user">The user to check if they can work with drafts of this document.</param>
        /// <returns>True if the user can work with drafts of the document, false otherwise.</returns>
        public override bool UserCanWorkWithDrafts(User user)
        {
            return user.GetDocumentOwner(Group).Id == Originator.Id;
        }

        /// <summary>
        /// Additional checks that a derived class would need to make
        /// </summary>
        /// <param name="meetingToBeRaisedAt">Meeting revision is being raised at</param>
        protected abstract void AdditionalNewRevisionChecks(Meeting meetingToBeRaisedAt);
    }
}
