using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Collaborations;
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
        private const int InitialRevisionNumber = 0;

        /// <summary>
        /// <see cref="Classification"/> of the revision.
        /// </summary>
        private Classification _classification;

        /// <summary>
        /// <see cref="Releasability"/> of the revision.
        /// </summary>
        private Releasability _releasability;

        /// <summary>
        /// Member variable behind property <see cref="Meeting"/>.
        /// </summary>
        private Meeting _meeting;

        /// <summary>
        /// Initializes a new instance of the <see cref="Revision"/> class.
        /// </summary>
        /// <param name="revisionNumber">Number for this revision.</param>
        /// <param name="meeting">The <see cref="Meeting"/> the <see cref="Revision"/> is raised at.</param>
        /// <param name="classification">The <see cref="Classification"/> of the <see cref="Revision"/>.</param>
        /// <param name="releasability">The <see cref="Releasability"/> of the <see cref="Revision"/>.</param>
        /// <param name="document">Document revision is against.</param>
        /// <param name="id">The Id of the Revision of the document. Set to a default int as this is created by Entity Framework.</param>
        /// <remarks>
        /// Called when a new document revision is created (that is not a working paper).
        /// The Revision is set up with the current date as the approved date, the meeting
        /// that the revision belongs to, the Classification, Releasability and the Id which
        /// is passed to the base constructor <see cref="DataStoreEntityBase"/>.
        /// </remarks>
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
                    "Non capability team document revisions must not be submitted against a meeting",
                    nameof(document));
            }

            RevisionNumber = revisionNumber;
            Classification = classification;
            Releasability = releasability;
            Document = document;
            Meeting = meeting;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Revision"/> class.
        /// </summary>
        /// <param name="revisionNumber">Number for this revision.</param>
        /// <param name="classification">The <see cref="Classification"/> of the <see cref="Revision"/>.</param>
        /// <param name="releasability">The <see cref="Releasability"/> of the <see cref="Revision"/>.</param>
        /// <param name="document">Document revision is against.</param>
        /// <param name="id">The Id of the Revision of the document. Set to a default int as this is created by Entity Framework.</param>
        /// <remarks>
        /// Called when a new document revision is created (that is not a working paper).
        /// The Revision is set up with the current date as the approved date, the meeting
        /// that the revision belongs to, the Classification, Releasability and the Id which
        /// is passed to the base constructor <see cref="DataStoreEntityBase"/>.
        /// </remarks>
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
                    nameof(document));
            }

            RevisionNumber = revisionNumber;
            Classification = classification;
            Releasability = releasability;
            Document = document;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Revision"/> class.
        /// </summary>
        /// <remarks>
        /// Constructor for Entity Framework.
        /// </remarks>
        protected Revision()
        {
        }

        /// <summary>
        /// Gets time the revision was approved for community viewing.
        /// </summary>
        public DateTime? ApprovedDate { get; private set; }

        /// <summary>
        /// Gets revision number of the document.
        /// </summary>
        public int RevisionNumber { get; private set; }

        /// <summary>
        /// Gets the document number of the revision.
        /// </summary>
        public string DocumentNumber => Document.RevisionDocumentNumber(RevisionNumber);

        /// <summary>
        /// Gets the document name of the revision.
        /// </summary>
        public string DocumentName => Document.RevisionDocumentName(RevisionNumber);

        /// <summary>
        /// Gets the status of the revision.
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
        /// Gets or sets the <see cref="Classification"/> of the revision.
        /// </summary>
        public virtual Classification Classification
        {
            get
            {
                return _classification;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(Classification));
                }

                _classification = value;
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="Releasability"/> of the revision.
        /// </summary>
        public virtual Releasability Releasability
        {
            get
            {
                return _releasability;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(Releasability));
                }

                _releasability = value;
            }
        }

        /// <summary>
        /// Gets the document this revision belongs to.
        /// </summary>
        public virtual Document Document { get; private set; }

        /// <summary>
        /// Gets or sets all collaborations for this revision.
        /// </summary>
        public virtual ICollection<DocumentCollaboration> Collaborations { get; set; }

        /// <summary>
        /// Gets the active collaboration for the revision (or null if one does not exist).
        /// </summary>
        public DocumentCollaboration ActiveCollaboration
        {
            get
            {
                var activeCollaboration = default(DocumentCollaboration);

                if (Collaborations != null)
                {
                    activeCollaboration = Collaborations.FirstOrDefault(
                        collaboration => collaboration.IsClosed == false);
                }

                return activeCollaboration;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the revision is the first revision for a document.
        /// </summary>
        public bool IsInitialRevision => RevisionNumber == InitialRevisionNumber;

        /// <summary>
        /// Gets a value indicating whether this revision is the latest revision.
        /// </summary>
        public bool IsLatestRevision
        {
            get
            {
                return Document.Revisions.OrderBy(r => r.RevisionNumber).Last() == this;
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="Meeting"/> the <see cref="Revision"/> was raised at.
        /// </summary>
        public virtual Meeting Meeting
        {
            get
            {
                return _meeting;
            }

            set
            {
                if (value == null && Document is CapabilityTeamDocument)
                {
                    throw new ArgumentNullException(nameof(Meeting), "A revision must be submitted to a meeting");
                }

                _meeting = value;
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
        /// Sets the status of the revision to <see cref="RevisionStatus.ApprovedForComments"/>.
        /// </summary>
        public void SetToApprovedForComments()
        {
            Status = RevisionStatus.ApprovedForComments;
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
    }
}
