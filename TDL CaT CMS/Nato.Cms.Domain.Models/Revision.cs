using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// The <see cref="Revision"/> of a <see cref="Document"/>
    /// </summary>
    public class Revision : DataStoreEntityBase
    {
        /// <summary>
        /// The number of the first <see cref="Revision"/> of a <see cref="Document"/>.
        /// </summary>
        private const int InitialRevisionNumber = 0;

        /// <summary>
        /// The <see cref="Classification"/> of the <see cref="Revision"/>.
        /// </summary>
        private Classification _classification;

        /// <summary>
        /// The <see cref="Releasability"/> of the <see cref="Revision"/>.
        /// </summary>
        private Releasability _releasability;

        /// <summary>
        /// Member variable behind property <see cref="Meeting"/>.
        /// </summary>
        private Meeting _meeting;

        /// <summary>
        /// Initializes a new instance of the <see cref="Revision"/> class.
        /// </summary>
        /// <param name="revisionNumber">Number for this <see cref="Revision"/>.</param>
        /// <param name="meeting">The <see cref="Meeting"/> the <see cref="Revision"/> is raised at.</param>
        /// <param name="classification">The <see cref="Classification"/> of the <see cref="Revision"/>.</param>
        /// <param name="releasability">The <see cref="Releasability"/> of the <see cref="Revision"/>.</param>
        /// <param name="document"><see cref="Document"/> <see cref="Revision"/> is against.</param>
        /// <param name="id">The Id of the <see cref="Revision"/> of the <see cref="Document"/>. Set to a default int as this is created by Entity Framework.</param>
        /// <remarks>
        /// Called when a new <see cref="Document"/> <see cref="Revision"/> is created (that is not a <see cref="PaperType.WorkingPaper"/>).
        /// The <see cref="Revision"/> is set up with the current date as the approved date, the <see cref="Meeting"/>
        /// that the <see cref="Revision"/> belongs to, the <see cref="Classification"/>, <see cref="Releasability"/> and the Id which
        /// is passed to the base constructor <see cref="DataStoreEntityBase"/>.
        /// </remarks>
        public Revision(
            int revisionNumber,
            Meeting meeting,
            Classification classification,
            Releasability releasability,
            Document document,
            string title = "",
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
            Title = title != string.Empty ?
                    title : document.Title;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Revision"/> class.
        /// </summary>
        /// <param name="revisionNumber">Number for this <see cref="Revision"/>.</param>
        /// <param name="classification">The <see cref="Classification"/> of the <see cref="Revision"/>.</param>
        /// <param name="releasability">The <see cref="Releasability"/> of the <see cref="Revision"/>.</param>
        /// <param name="document"><see cref="Document"/> <see cref="Revision"/> is against.</param>
        /// <param name="id">The Id of the <see cref="Revision"/> of the <see cref="Document"/>. Set to a default int as this is created by Entity Framework.</param>
        /// <remarks>
        /// Called when a new <see cref="Document"/> <see cref="Revision"/> is created (that is not a <see cref="PaperType.WorkingPaper"/>).
        /// The <see cref="Revision"/> is set up with the current date as the approved date, the <see cref="Meeting"/>
        /// that the <see cref="Revision"/> belongs to, the <see cref="Classification"/>, <see cref="Releasability"/> and the Id which
        /// is passed to the base constructor <see cref="DataStoreEntityBase"/>.
        /// </remarks>
        public Revision(
            int revisionNumber,
            Classification classification,
            Releasability releasability,
            Document document,
            string title = "",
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
            Title = title != string.Empty ?
                    title : document.Title;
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
        /// Gets time the <see cref="Revision"/> was approved for community viewing.
        /// </summary>
        public DateTime? ApprovedDate { get; private set; }

        /// <summary>
        /// Gets <see cref="Revision"/> number of the <see cref="Document"/>.
        /// </summary>
        public int RevisionNumber { get; private set; }

        /// <summary>
        /// Gets the <see cref="Document.DocumentNumber"/> number of the <see cref="Revision"/>.
        /// </summary>
        public string DocumentNumber => Document.RevisionDocumentNumber(RevisionNumber);

        /// <summary>
        /// Gets the <see cref="Document.DocumentName"/> of the <see cref="Revision"/>.
        /// </summary>
        public string DocumentName => Document.RevisionDocumentName(RevisionNumber);

        /// <summary>
        /// Gets the <see cref="RevisionStatus"/> of the <see cref="Revision"/>.
        /// </summary>
        public RevisionStatus Status { get; private set; }

        /// <summary>
        /// Gets or sets the draft <see cref="File"/> for the <see cref="Revision"/>.
        /// </summary>
        public virtual File DraftFile { get; set; }

        /// <summary>
        /// Gets or sets the published <see cref="File"/> for the <see cref="Revision"/>.
        /// </summary>
        public virtual File PublishedFile { get; set; }

        /// <summary>
        /// Gets or sets the original published <see cref="File"/> (before conversion to PDF) for the <see cref="Revision"/>.
        /// </summary>
        public virtual File PublishedOriginalFile { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Classification"/> of the <see cref="Revision"/>.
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
        /// Gets or sets the <see cref="Releasability"/> of the <see cref="Revision"/>.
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
        /// Gets the <see cref="Document"/> this <see cref="Revision"/> belongs to.
        /// </summary>
        public virtual Document Document { get; private set; }

        /// <summary>
        /// Gets or sets all collaborations for this <see cref="Revision"/>.
        /// </summary>
        public virtual ICollection<DocumentCollaboration> Collaborations { get; set; }

        /// <summary>
        /// Gets the active <see cref="DocumentCollaboration"/> for the <see cref="Revision"/> (or null if one does not exist).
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
        /// Gets a value indicating whether the <see cref="Revision"/> is the first <see cref="Revision"/> for a <see cref="Document"/>.
        /// </summary>
        public bool IsInitialRevision => RevisionNumber == InitialRevisionNumber;

        /// <summary>
        /// Gets a value indicating whether this <see cref="Revision"/> is the latest <see cref="Revision"/>.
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
        /// Gets or sets the <see cref="Title"/> of the <see cref="Revision"/>.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Sets to <see cref="RevisionStatus.Approved"/> and the date of the approval.
        /// </summary>
        /// <param name="approvedDate">The date that the <see cref="Revision"/> was <see cref="RevisionStatus.Approved"/>.</param>
        public void SetToApproved(DateTime approvedDate)
        {
            Status = RevisionStatus.Approved;
            ApprovedDate = approvedDate;
        }

        /// <summary>
        /// Set to <see cref="RevisionStatus.ApprovedForComments"/>.
        /// </summary>
        public void SetToApprovedForComments()
        {
            Status = RevisionStatus.ApprovedForComments;
        }

        /// <summary>
        /// Set to <see cref="RevisionStatus.ApprovalPending"/>.
        /// </summary>
        public void SetToDraft()
        {
            Status = RevisionStatus.Draft;
        }

        /// <summary>
        /// Set to <see cref="RevisionStatus.ApprovalPending"/>.
        /// </summary>
        public void SetToApprovalPending()
        {
            Status = RevisionStatus.ApprovalPending;
        }

        /// <summary>
        /// Set to <see cref="RevisionStatus.UnderCollaboration"/>.
        /// </summary>
        public void SetToUnderCollaboration()
        {
            Status = RevisionStatus.UnderCollaboration;
        }

        /// <summary>
        /// Set to <see cref="RevisionStatus.UnderReview"/>.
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
