using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using DocumentFormat.OpenXml.Office2010.Word;


namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Revision of a document
    /// </summary>
    public class Revision : DataStoreEntityBase<Revision, int>
    {
        private Meeting m_meeting;
        private File m_file;
        private Classification m_classification;
        private Releasability m_releasability;

        /// <summary>
        /// Title of the Document
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Time the revision was accepted for community viewing
        /// </summary>
        public DateTime? AcceptedDate { get; private set; }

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
                MeetingId = m_meeting.Id;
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
                FileId = m_file.Id;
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
                ClassificationId = m_classification.Id;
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
                ReleasabilityId = m_releasability.Id;
            }
        }

        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected Revision() { }


        public Revision(string title, int revsionNumber, Meeting meeting, Classification classification, Releasability releasability, File file, int id = default (int))
            : base(id)
        {
            if (file == null)
                throw new ArgumentNullException("file", "Revision must have an associated file");

            Meeting = meeting;
            Title = title;
            RevisionNumber = revsionNumber;
            File = file;
            Classification = classification;
            Releasability = releasability;
        }

        /// <summary>
        /// Foreign key for meeting
        /// </summary>
        [ForeignKey("Meeting")]
        public int MeetingId { get; private set; }

        /// <summary>
        /// Foreign key for file id
        /// </summary>
        [ForeignKey("File")]
        public int FileId { get; private set; }

        /// <summary>
        /// Classification of the file
        /// </summary>
        [ForeignKey("Classification")]
        public int ClassificationId { get; private set; }

        /// <summary>
        /// Releasability of the file
        /// </summary>
        [ForeignKey("Releasability")]
        public int ReleasabilityId { get; private set; }


        //TODO Remove this link 
        public virtual Document Document { get; set; }

        [ForeignKey("Document")]
        public int DocumentId { get; set; }


    }
}
