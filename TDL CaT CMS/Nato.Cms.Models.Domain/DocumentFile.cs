using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a file
    /// </summary>
    public class DocumentFile : DataStoreEntityBase<DocumentFile, int>
    {
        private static readonly DateTime MinDateTime = new DateTime(1910, 01, 01, 00, 00, 00);
        /// <summary>
        /// Name of the file
        /// </summary>
        [DisplayName("Document Name")]
        public string Name { get; set; }
        
        /// <summary>
        /// Title of the Document
        /// </summary>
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

        public int ConfigItemId { get; private set; }

        [DisplayName("DLCP Number")]
        public int? DLCPNumber { get; private set; }

        /// <summary>
        /// Type of the document
        /// </summary>
        [ForeignKey("DocType")]
        public int DocTypeId { get; private set; }

        /// <summary>
        /// Revision number of the document
        /// </summary>
        [DisplayName("Revison Number")]
        public int RevisionNumber { get; set; }

        [ForeignKey("Meeting")]
        public int MeetingId { get; private set; }

        public int NationId { get; private set; }

        public int CurrentFileTypeId { get; private set; }

        [ForeignKey("Author")]
        public int? AuthorId { get; private set; }

        public void SetFileType(int newTypeId)
        {
            CurrentFileTypeId = newTypeId;
        }

        public void SetConfigItemIdToDummyId()
        {
            ConfigItemId = 0;
        }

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
        /// <param name="authorId"></param>
        /// <param name="id">Datastore id of the file</param>
        /// <param name="nationId"></param>
        /// <param name="fileTypeId"></param>
        /// <param name="DLCPNumb">nullable as some document types do not have a DLCP attached to them</param>
        public DocumentFile(int meetingId, int classificationId, int releasabiliyId, int docTypeId, int configItemId, int nationId, int fileTypeId, int? DLCPNumb, int authorId, int id = default(int)): base(id)
        {
            MeetingId = meetingId;
            UploadedTime = DateTime.UtcNow;
            AcceptedTime = MinDateTime;
            ReleasabilityId = releasabiliyId;
            ClassificationId = classificationId;
            DocTypeId = docTypeId;
            ConfigItemId = configItemId;
            NationId = nationId;
            CurrentFileTypeId = fileTypeId;
            DLCPNumber = DLCPNumb;
            AuthorId = authorId;
        }

        public virtual Meeting Meeting { get; set; }

        public virtual Classification Classification { get; set; }

        public virtual Releasability Releasability { get; set; }

        public virtual DocumentType DocType { get; set; }

        public virtual User Author { get; set; }
    }
}
