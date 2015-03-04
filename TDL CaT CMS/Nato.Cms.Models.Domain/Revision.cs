using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class FileRevision : FileBase
    {
        /// <summary>
        /// Title of the Document
        /// </summary>
        public string Title { get; set; }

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
        /// Revision number of the document
        /// </summary>
        [DisplayName("Revison Number")]
        public int RevisionNumber { get; private set; }

        /// <summary>
        /// meeting Revision was created in
        /// </summary>
        [ForeignKey("Meeting")]
        public int MeetingId { get; private set; }

        [ForeignKey("Document")]
        public int DocumentId { get; private set; }

        public void SetDocId(int id)
        {
            Document = null;
            DocumentId = id;
        }

        protected FileRevision() { }

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="meetingId">ID of the meeting the revision is attached to</param>
        /// <param name="classificationId">classification of the revision</param>
        /// <param name="releasabilityId">Releasability of the revision</param>
        /// <param name="revNumber">revision Number</param>
        /// <param name="title">Title for that revision</param>
        /// /// <param name="docid">Id of the document the revision refers to</param>
        /// parameters for the FileBase class
        /// <param name="name">file Name</param>
        /// <param name="fileTypeId">docx,pdf,xslx,etc</param>
        /// <param name="userId">user creating the revision</param>
        /// <param name="id"></param>
        public FileRevision(int meetingId,int classificationId, int releasabilityId,int revNumber,string title,int docid, string name, int fileTypeId,int userId,int id = default (int)):base (name,fileTypeId,userId,id)
        {
            MeetingId = meetingId;
            ClassificationId = classificationId;
            ReleasabilityId = releasabilityId;
            Title = title;
            DocumentId = docid;
            RevisionNumber = revNumber;
        }

        public virtual Meeting Meeting { get; set; }

        public virtual Classification Classification { get; set; }

        public virtual Releasability Releasability { get; set; }

        public virtual Document Document { get; set; }
    }
}
