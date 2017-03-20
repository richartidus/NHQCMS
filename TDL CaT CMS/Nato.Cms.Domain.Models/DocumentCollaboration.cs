using System;
using System.Collections.Generic;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Details on a phase of collaboration on a document
    /// </summary>
    public class DocumentCollaboration : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentCollaboration"/> class.
        /// </summary>
        /// <param name="endDate">End date of the collaboration</param>
        /// <param name="revision">Revision of document to be collaborated on</param>
        public DocumentCollaboration(DateTime endDate, Revision revision)
        {
            StartDate = DateTime.UtcNow;
            TargetEndDate = endDate.ToEndOfDay();
            Revision = revision;
            Collaborators = new List<Collaborator>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentCollaboration"/> class.
        /// </summary>
        protected DocumentCollaboration()
        {
        }

        /// <summary>
        /// Gets the date when collaboration is intended to start.
        /// </summary>
        public DateTime StartDate { get; private set; }

        /// <summary>
        /// Gets the date when collaboration is intended to end
        /// </summary>
        public DateTime TargetEndDate { get; private set; }

        /// <summary>
        /// Gets or sets the date when collaboration ends
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Gets the status of the collaboration.
        /// </summary>
        public DocumentCollaborationStatus Status
        {
            get
            {
                var status = DocumentCollaborationStatus.Open;
                if (EndDate != null || TargetEndDate <= DateTime.UtcNow)
                {
                    status = DocumentCollaborationStatus.Closed;
                }

                return status;
            }
        }

        /// <summary>
        /// Gets the revision of the document being collaborated on.
        /// </summary>
        public virtual Revision Revision { get; private set; }

        /// <summary>
        /// Gets the user who started the collaboration
        /// </summary>
        public virtual User OriginatorUser { get; private set; }

        /// <summary>
        /// Gets the collaborators working on the document
        /// </summary>
        public virtual ICollection<Collaborator> Collaborators { get; private set; }

        /// <summary>
        /// Gets or sets the messages submitted within the collaboration.
        /// </summary>
        public virtual ICollection<CollaborationMessage> CollaborationMessages { get; set; }

        /// <summary>
        /// Set the user who started the collaboration
        /// </summary>
        /// <param name="user">The user who started the collaboration.</param>
        public void SetUserWhoStartedCollaboration(User user)
        {
            if (user != null)
            {
                OriginatorUser = user;
                Collaborators.Add(new Collaborator(user, CollaborationRight.ReadWrite));
            }
        }
    }
}
