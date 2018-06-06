using System;
using System.Collections.Generic;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Collaborations
{
    /// <summary>
    /// Details on a phase of collaboration on a document.
    /// </summary>
    public class DocumentCollaboration : DataStoreEntityBase
    {
        /// <summary>
        /// The expiry period for a collaboration, in days.
        /// </summary>
        private const int ExpiryPeriodDays = 1;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentCollaboration"/> class.
        /// </summary>
        /// <param name="endDate">End date of the collaboration.</param>
        /// <param name="revision">Revision of document to be collaborated on.</param>
        /// <param name="user">User that started the collaboration.</param>
        /// <param name="id">The Id of the collaboration.</param>
        public DocumentCollaboration(DateTime endDate, Revision revision, User user, int id = default(int))
            : base(id)
        {
            StartDate = DateTime.UtcNow;
            TargetEndDate = endDate.ToEndOfDay();
            Revision = revision ?? throw new ArgumentNullException(nameof(revision), $"{nameof(revision)} cannot be null.");
            OriginatorUser = user ?? throw new ArgumentNullException(nameof(user), $"{nameof(user)} cannot be null.");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentCollaboration"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework purposes.</remarks>
        protected DocumentCollaboration()
        {
        }

        /// <summary>
        /// Gets the date when collaboration is intended to start.
        /// </summary>
        public DateTime StartDate { get; private set; }

        /// <summary>
        /// Gets or sets the date when collaboration is intended to end.
        /// </summary>
        public DateTime TargetEndDate { get; set; }

        /// <summary>
        /// Gets or sets the date when collaboration ends.
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="DocumentCollaboration"/> is allowed to expire.
        /// </summary>
        /// <remarks>If set to true, the <see cref="OriginatorUser"/> is requested to either acknowledge or extend the <see cref="DocumentCollaboration"/>.</remarks>
        public bool AllowToExpire { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="OriginatorUser"/> has been notified of the
        /// <see cref="DocumentCollaboration"/>s expiration or extension.
        /// </summary>
        public bool AwaitingOriginatorAcknowledgement { get; set; }

        /// <summary>
        /// Gets the status of the collaboration.
        /// </summary>
        public DocumentCollaborationStatus Status
        {
            get
            {
                var status = DocumentCollaborationStatus.Open;
                if (IsClosed)
                {
                    status = DocumentCollaborationStatus.Closed;
                }
                else if (AwaitingOriginatorAcknowledgement)
                {
                    status = DocumentCollaborationStatus.AwaitingAcknowledgement;
                }
                else if (IsDueToExpire)
                {
                    status = DocumentCollaborationStatus.DueToExpire;
                }

                return status;
            }
        }

        /// <summary>
        /// Gets or sets the revision of the document being collaborated on.
        /// </summary>
        public virtual Revision Revision { get; set; }

        /// <summary>
        /// Gets or sets the user who started the collaboration.
        /// </summary>
        public virtual User OriginatorUser { get; set; }

        /// <summary>
        /// Gets the collaborators working on the document.
        /// </summary>
        public virtual ICollection<Collaborator> Collaborators { get; private set; } = new List<Collaborator>();

        /// <summary>
        /// Gets or sets the messages submitted within the collaboration.
        /// </summary>
        public virtual ICollection<CollaborationMessage> CollaborationMessages { get; set; } = new List<CollaborationMessage>();

        /// <summary>
        /// Gets a value indicating whether the <see cref="DocumentCollaboration"/> is closed.
        /// </summary>
        public bool IsClosed
        {
            get
            {
                return EndDate != null;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the <see cref="DocumentCollaboration"/> has expired.
        /// </summary>
        public bool IsExpired
        {
            get
            {
                return TargetEndDate < DateTime.UtcNow;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the <see cref="DocumentCollaboration"/> is due to expire.
        /// </summary>
        public bool IsDueToExpire
        {
            get
            {
                return IsExpired == false && TargetEndDate <= ToEndOfDay(DateTime.UtcNow.AddDays(ExpiryPeriodDays));
            }
        }

        /// <summary>
        /// Sets a given DateTime to the end of the day.
        /// </summary>
        /// <param name="datetime">The DateTime to set.</param>
        /// <returns>The same DateTime but with the time set to the end of the day.</returns>
        private DateTime ToEndOfDay(DateTime datetime)
        {
            return new DateTime(datetime.Year, datetime.Month, datetime.Day, 23, 59, 59);
        }
    }
}
