using System;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represent a file.
    /// </summary>
    public class File : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="File"/> class.
        /// </summary>
        /// <param name="name">File name</param>
        /// <param name="type">File type</param>
        /// <param name="author">File Author</param>
        /// <param name="uploadedTime">file upload time</param>
        /// <param name="id">Database Id</param>
        public File(string name, FileType type, User author, DateTime? uploadedTime, int id)
            : base(id)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name), $"{nameof(name)} cannot null.");
            Type = type ?? throw new ArgumentNullException(nameof(type), $"{nameof(type)} cannot null.");
            Author = author ?? throw new ArgumentNullException(nameof(author), $"{nameof(author)} cannot null.");

            // Default to UTC now if no uploaded time provided.
            UploadedDate = uploadedTime ?? DateTime.UtcNow;
        }

        /// <summary>
         /// Initializes a new instance of the <see cref="File"/> class.
         /// </summary>
         /// <param name="name">File name</param>
         /// <param name="type">File type</param>
         /// <param name="author">File Author</param>
        public File(string name, FileType type, User author)
            : this(name, type, author, null, default(int))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="File"/> class.
        /// </summary>
        /// <remarks>Used by Entity Framework.</remarks>
        protected File()
        {
        }

        /// <summary>
        /// Gets or sets name of the file.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets type of file.
        /// </summary>
        public virtual FileType Type { get; private set; }

        /// <summary>
        /// Gets the author of the file.
        /// </summary>
        public virtual User Author { get; private set; }

        /// <summary>
        /// Gets time the file was uploaded
        /// </summary>
        public DateTime UploadedDate { get; private set; }

        /// <summary>
        /// Gets the full file name.
        /// </summary>
        public string FullFileName => $"{Name}.{Type.Extension}";

        /// <summary>
        /// Gets or sets navigation property to revision if file is a draft. DO NOT USE.
        /// </summary>
        /// <remarks>
        /// This should be removed after DMT has been ran.
        /// </remarks>
        public virtual Revision DmtOnlyRevisionDraftFile { get; set; }

        /// <summary>
        /// Gets or sets navigation property to revision if file is published. DO NOT USE.
        /// </summary>
        /// <remarks>
        /// This should be removed after DMT has been ran.
        /// </remarks>
        public virtual Revision DmtOnlyRevisionPublishFile { get; set; }

        /// <summary>
        /// Gets or sets navigation property to revision if file is published original. DO NOT USE.
        /// </summary>
        /// <remarks>
        /// This should be removed after DMT has been ran.
        /// </remarks>
        public virtual Revision DmtOnlyRevisionPublishOriginalFile { get; set; }
    }
}
