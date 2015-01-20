using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class FileBase : DataStoreEntityBase<FileBase,int>
    {
        public static readonly DateTime MinDateTime = new DateTime(1910, 01, 01, 00, 00, 00);
        /// <summary>
        /// Name of the file
        /// </summary>
        [DisplayName("Document Name")]
        public string Name { get; private set; }

        /// <summary>
        /// Time the file was uploaded
        /// </summary>
        public DateTime UploadedDate { get; private set; }

        /// <summary>
        /// Time the file was accepted for community viewing
        /// </summary>
        public DateTime AcceptedDate { get; private set; }

        /// <summary>
        /// Status of the document
        /// </summary>
        public FileStatus Status { get; private set; }

        [ForeignKey("FileType")]
        public int CurrentFileTypeId { get; private set; }

        [ForeignKey("Author")]
        public int? AuthorId { get; private set; }

        public void SetFileType(int newTypeId)
        {
            CurrentFileTypeId = newTypeId;
        }

        public void ChangeStatus(FileStatus status)
        {
            Status = status;
            if(status.Equals(FileStatus.Accepted))
                AcceptedDate = DateTime.UtcNow;
        }

        protected FileBase(){}

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">file Name</param>
        /// <param name="fileTypeId">docx,pdf,xslx,etc</param>
        /// <param name="userId">user creating the file</param>
        /// <param name="id"></param>
        public FileBase(string name, int fileTypeId, int userId, int id = default (int)) : base(id)
        {
            Name = name;
            CurrentFileTypeId = fileTypeId;
            Status = FileStatus.Draft;
            UploadedDate = DateTime.UtcNow;
            AcceptedDate = MinDateTime;
            AuthorId = userId;
        }

        public virtual User Author { get; set; }

        public virtual FileType FileType { get; set; }
    }
}
