using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Exceptions;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Revision of a document
    /// </summary>
    public class Revision : DataStoreEntityBase
    {
        /// <summary>
        /// The number of the first revision of a document.
        /// </summary>
        private const int INITIAL_REVISION_NUMBER = 0;

        private Classification m_classification;

        /// <summary>
        /// Member variable behind property <see cref="Meeting"/>
        /// </summary>
        private Meeting m_meeting;

        private Releasability m_releasability;

        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected Revision()
        {
        }

        /// <summary>
        /// Called when a new document revision is created (that is not a working paper).
        /// The Revision is set up with the current date as the approved date, the meeting
        /// that the revision belongs to, the Classification, Releasability and the Id which
        /// is passed to the base constructor <see cref="DataStoreEntityBase"/>.
        /// </summary>
        /// <param name="revisionNumber">Containing the new revision of the <see cref="Document"/>.</param>
        /// <param name="meeting">The Meeting object that this Revision of the Document belongs to.</param>
        /// <param name="classification">The Classification for this Document's revision.</param>
        /// <param name="releasability">The Releasability of the Document.</param>
        /// <param name="document">Document </param>
        /// <param name="id">The Id of the Revision of the document. Set to a default int as this is created by Entity Framework.</param>
        public Revision(
            int revisionNumber,
            Meeting meeting,
            Classification classification,
            Releasability releasability,
            Document document,
            int id = default(int))
            : base(id)
        {
            if (document is ImsDocument)
            {
                throw new ArgumentException(
                    "Non capability team document revisions must not be submitted against a meeting");
            }

            RevisionNumber = revisionNumber;
            Classification = classification;
            Releasability = releasability;
            Document = document;
            Meeting = meeting;
        }

        /// <summary>
        /// Called when a new document revision is created (that is not a working paper).
        /// The Revision is set up with the current date as the approved date, the meeting
        /// that the revision belongs to, the Classification, Releasability and the Id which
        /// is passed to the base constructor <see cref="DataStoreEntityBase"/>.
        /// </summary>
        /// <param name="revisionNumber">Containing the new revision of the <see cref="Document"/>.</param>
        /// <param name="classification">The Classification for this Document's revision.</param>
        /// <param name="releasability">The Releasability of the Document.</param>
        /// <param name="document">Document this revision is for</param>
        /// <param name="id">The Id of the Revision of the document. Set to a default int as this is created by Entity Framework.</param>
        public Revision(
            int revisionNumber,
            Classification classification,
            Releasability releasability,
            Document document,
            int id = default(int))
            : base(id)
        {
            if (document is CapabilityTeamDocument)
            {
                throw new ArgumentException(
                    "Capability team document revisions must be submitted at a meeting",
                    "document");
            }

            RevisionNumber = revisionNumber;
            Classification = classification;
            Releasability = releasability;
            Document = document;
        }

        /// <summary>
        /// Time the revision was approved for community viewing
        /// </summary>
        public DateTime? ApprovedDate { get; private set; }

        /// <summary>
        /// Revision number of the document
        /// </summary>
        public int RevisionNumber { get; private set; }

        /// <summary>
        /// Returns the document number of the revision
        /// </summary>
        public string DocumentNumberForRevision
        {
            get { return Document.DocumentNumberForRevision(RevisionNumber); }
        }

        /// <summary>
        /// Status of the revision
        /// </summary>
        public RevisionStatus Status { get; private set; }

        /// <summary>
        /// Gets or sets the draft <see cref="File"/> for the revision.
        /// </summary>
        public virtual File DraftFile { get; set; }

        /// <summary>
        /// Gets or sets the published <see cref="File"/> for the revision.
        /// </summary>
        public virtual File PublishedFile { get; set; }

        /// <summary>
        /// Gets or sets the original published <see cref="File"/> (before conversion to PDF) for the revision.
        /// </summary>
        public virtual File PublishedOriginalFile { get; set; }

        /// <summary>
        /// Classification of the revision
        /// </summary>
        public virtual Classification Classification
        {
            get
            {
                return m_classification;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Classification");
                }

                m_classification = value;
            }
        }

        /// <summary>
        /// Releasability of the revision
        /// </summary>
        public virtual Releasability Releasability
        {
            get
            {
                return m_releasability;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Releasability");
                }

                m_releasability = value;
            }
        }

        /// <summary>
        /// Document this revision belongs to
        /// </summary>
        public virtual Document Document { get; private set; }

        /// <summary>
        /// All collaborations for this revision.
        /// </summary>
        public virtual ICollection<DocumentCollaboration> Collaborations { get; set; }

        /// <summary>
        /// The active collaboration for the revision (or null if one does not exist).
        /// </summary>
        public DocumentCollaboration ActiveCollaboration
        {
            get
            {
                var activeCollaboration = default(DocumentCollaboration);

                if (Collaborations != null)
                {
                    activeCollaboration = Collaborations.FirstOrDefault(
                        collaboration =>
                            collaboration.TargetEndDate.Date >= DateTime.UtcNow.Date
                            && collaboration.EndDate == null);
                }

                return activeCollaboration;
            }
        }

        /// <summary>
        /// Checks if the revision is the first revision for a document.
        /// </summary>
        public bool IsInitialRevision
        {
            get { return RevisionNumber == INITIAL_REVISION_NUMBER; }
        }

        /// <summary>
        /// Meeting Revision was raised
        /// </summary>
        public virtual Meeting Meeting
        {
            get
            {
                return m_meeting;
            }

            set
            {
                if (value == null && Document is CapabilityTeamDocument)
                {
                    throw new ArgumentNullException("Meeting", "A revision must be submitted to a meeting");
                }

                m_meeting = value;
            }
        }

        /// <summary>
        /// Sets the date the revision was approved.
        /// As the date is set when the <see cref="RevisionStatus"/> is set to approved, the <see cref="Status"/>
        /// is also set to Approved.
        /// </summary>
        /// <param name="approvedDate">The date that the revision was approved.</param>
        public void SetToApproved(DateTime approvedDate)
        {
            Status = RevisionStatus.Approved;
            ApprovedDate = approvedDate;
        }

        /// <summary>
        /// Rejects the revision sending it back to draft
        /// </summary>
        public void SetToDraft()
        {
            Status = RevisionStatus.Draft;
        }

        /// <summary>
        /// Request that the document is published
        /// </summary>
        public void SetToApprovalPending()
        {
            Status = RevisionStatus.ApprovalPending;
        }

        /// <summary>
        /// Set to start collaboration
        /// </summary>
        public void SetToUnderCollaboration()
        {
            Status = RevisionStatus.UnderCollaboration;
        }

        /// <summary>
        /// Set to Under Review
        /// </summary>
        public void SetToUnderReview()
        {
            if (Status != RevisionStatus.Draft)
            {
                throw new CannotChangeRevisionStatusException(
                    "Cannot set revision to under review as it is not in draft");
            }

            Status = RevisionStatus.UnderReview;
        }

        /// <summary>
        /// Attaches a file to the revision
        /// </summary>
        /// <param name="file">File to be attached</param>
        public void AttachFile(File file)
        {
            if (file == null)
            {
                throw new ArgumentNullException("file");
            }

            File = file;
        }
    }
}
