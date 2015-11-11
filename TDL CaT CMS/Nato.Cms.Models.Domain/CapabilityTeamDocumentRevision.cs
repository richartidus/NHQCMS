using System;
using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Revision of a document
    /// </summary>
    public class CapabilityTeamDocumentRevision : Revision
    {

        /// <summary>
        /// Member variable behind property <see cref="Meeting"/>
        /// </summary>
        private Meeting m_meeting;

        /// <summary>
        /// Meeting Revision was raised
        /// </summary>
        public virtual Meeting Meeting
        {
            get { return m_meeting; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("Meeting", "A revision must be submitted to a meeting");

                m_meeting = value;
            }
        }

        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected CapabilityTeamDocumentRevision() { }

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
        /// <param name="id">The Id of the Revision of the document. Set to a default int as this is created by Entity Framework.</param>
        public CapabilityTeamDocumentRevision(int revisionNumber, Meeting meeting, Classification classification, Releasability releasability, Document document, int id = default (int))
            : base(revisionNumber, classification, releasability, document, id)
        {
            Meeting = meeting;
        }
    }
}
