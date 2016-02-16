using System;

namespace Nato.Cms.Models.Domain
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
        /// <param name="classification">File Classification</param>
        /// <param name="releasability">File releasability</param>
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
        /// The revision this file belongs to.
        /// </summary>
        public virtual Revision Revision { get; set; }
    }
}
