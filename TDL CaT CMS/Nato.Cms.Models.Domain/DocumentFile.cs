using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a file
    /// </summary>
    public class DocumentFile:DataStoreEntityBase<DocumentFile,int>
    {
        private static readonly DateTime MinDateTime = new DateTime(1910,01,01,00,00,00);
        /// <summary>
        /// Name of the file
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// Location of the file
        /// </summary>
        public string Location { get; set; }

        public string Title { get; set; }

        /// <summary>
        /// Time the file was uploaded
        /// </summary>
        public DateTime UploadedTime { get; protected set; }

        /// <summary>
        /// Time the file was accepted for community viewing
        /// </summary>
        public DateTime AcceptedTime { get; protected set; }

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

        /// <summary>
        /// Status of the document
        /// </summary>
        public FileStatus Status { get; set; }

        [ForeignKey("ConfigItem")]
        public int ConfigItemId { get; private set; }

        /// <summary>
        /// Type of the document
        /// </summary>
        [ForeignKey("DocType")]
        public int DocTypeId { get; private set; }

        /// <summary>
        /// Revision number of the document
        /// </summary>
        public int RevisionNumber { get; set; }

        [ForeignKey("Meeting")]
        public int MeetingId { get; private set; }

        /// <summary>
        /// EF constructor
        /// </summary>
        protected DocumentFile() { }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="meetingId">ID of the meeting the document is attached to</param>
        /// <param name="classificationId"></param>
        /// <param name="releasabiliyId"></param>
        /// <param name="docTypeId"></param>
        /// <param name="configItemId"></param>
        /// <param name="id">Datastore id of the file</param>
        public DocumentFile(int meetingId,int classificationId,int releasabiliyId,int docTypeId,int configItemId, int id = default(int)) : base(id)
        {
            MeetingId = meetingId;
            UploadedTime = DateTime.UtcNow;
            AcceptedTime = MinDateTime;
            ReleasabilityId = releasabiliyId;
            ClassificationId = classificationId;
            DocTypeId = docTypeId;
            ConfigItemId = configItemId;
        }

        public virtual Meeting Meeting { get; set; }

        public virtual Classification Classification { get; set; }

        public virtual Releasability Releasability { get; set; }

        public virtual DocumentType DocType { get; set; }

        public virtual ConfigurationItem ConfigItem { get; set; }
    }
}
