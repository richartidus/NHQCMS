using System;

namespace Nato.Cms.Domain.Models
{
    public class File : DataStoreEntityBase
    {
        public static readonly DateTime MinDateTime = new DateTime(1910, 01, 01, 00, 00, 00);

        private User m_author;

        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected File()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">File name</param>
        /// <param name="type">File type</param>
        /// <param name="author">File Author</param>
        /// <param name="uploadedTime">file upload time</param>
        /// <param name="id">Database Id</param>
        public File(string name, FileType type, User author, DateTime? uploadedTime = null, int id = default(int))
            : base(id)
        {
            Name = name;
            Type = type;

            // would have set default argument as utc however that is not a compiled time constant so handle that here
            UploadedDate = uploadedTime ?? DateTime.UtcNow;
            m_author = author;
        }

        /// <summary>
        /// Type of file
        /// </summary>
        public virtual FileType Type { get; set; }

        /// <summary>
        /// Name of the file
        /// </summary>
        public string Name { get; set; }

        public string FullFileName
        {
            get { return string.Format("{0}.{1}", Name, Type.Extension); }
        }

        /// <summary>
        /// Time the file was uploaded
        /// </summary>
        public DateTime UploadedDate { get; private set; }

        /// <summary>
        /// Author of the file
        /// </summary>
        public virtual User Author
        {
            get
            {
                return m_author;
            }

            private set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Author");
                }

                m_author = value;
            }
        }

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
