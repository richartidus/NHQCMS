using System;

namespace Nato.Cms.Models.Domain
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
        /// Returns the document number for the Movement Record/
        /// </summary>
        public string RevisionNumberName
        {
            get { return string.Format("{0}-R{1}", Document.DocumentNumberBase, RevisionNumber); }
        }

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

      
        public Revision(int revsionNumber, Meeting meeting, Classification classification, Releasability releasability,int id = default (int))
            : base(id)
        {          
            Meeting = meeting;
            RevisionNumber = revsionNumber;
            Classification = classification;
            Releasability = releasability;
        }

        public void AttachFile(File file)
        {
            if (file == null)
                throw new ArgumentNullException("file");

            File = file;
        }

        /// <summary>
        /// Checks if the revision is the first revision for a document.
        /// </summary>
        public bool IsInitialRevision
        {
            get { return RevisionNumber == INITIAL_REVISION_NUMBER; }
        }

        public virtual DocumentVotingLink VotingLink { get; set; }
    }
}
