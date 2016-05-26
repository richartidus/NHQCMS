namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a file Type
    /// </summary>
    public class FileType : DataStoreEntityBase
    {
        /// <summary>
        /// EF constructor
        /// </summary>
        protected FileType()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="type">Type of file</param>
        /// <param name="extension">Extension</param>
        /// <param name="contentType">Content type of the file.</param>
        public FileType(string type, string extension, string contentType)
        {
            Extension = extension;
            Description = type;
            ContentType = contentType;
        }

        /// <summary>
        /// The extension for the file
        /// </summary>
        public string Extension { get; private set; }

        /// <summary>
        /// Description of the file type
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Content type of the file.
        /// </summary>
        public string ContentType { get; private set; }
    }
}
