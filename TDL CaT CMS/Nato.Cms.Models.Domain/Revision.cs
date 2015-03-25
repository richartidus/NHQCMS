using System;



namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Revision of a document
    /// </summary>
    public class Revision : DataStoreEntityBase
    {
        private Meeting m_meeting;
        private File m_file;
        private Classification m_classification;
        private Releasability m_releasability;

        /// <summary>
        /// Time the revision was approved for community viewing
        /// </summary>
        public DateTime? ApprovedDate { get; private set; }

        /// <summary>
        /// Revision number of the document
        /// </summary>
        public int RevisionNumber { get; private set; }

        /// <summary>
        /// Status of the revision
        /// </summary>
        public RevisionStatus Status { get; set; }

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
        /// File for the revision
        /// </summary>
        public virtual File File
        {
            get { return m_file; }
            set
            {
                m_file = value;
            }
        }

        /// <summary>
        /// Classification of the revision
        /// </summary>
        public virtual Classification Classification
        {
            get { return m_classification; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("Classification");

                m_classification = value;
            }
        }

        /// <summary>
        /// Releasability of the revision
        /// </summary>
        public virtual Releasability Releasability
        {
            get { return m_releasability; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("Releasability");

                m_releasability = value;
            }
        }
        
        /// <summary>
        /// Document this revision belongs to
        /// </summary>
        public virtual Document Document { get; private set; }


        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected Revision() { }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="revsionNumber"></param>
        /// <param name="meeting"></param>
        /// <param name="classification"></param>
        /// <param name="releasability"></param>
        /// <param name="file"></param>
        /// <param name="id"></param>
        public Revision(int revsionNumber, Meeting meeting, Classification classification, Releasability releasability, File file, int id = default (int))
            : base(id)
        {
            if (file == null)
                throw new ArgumentNullException("file", "Revision must have an associated file");

            Meeting = meeting;
            RevisionNumber = revsionNumber;
            File = file;
            Classification = classification;
            Releasability = releasability;
        }

    }
}
