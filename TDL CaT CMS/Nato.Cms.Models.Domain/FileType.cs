namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a file Type
    /// </summary>
    public class FileType: DataStoreEntityBase<int>
    {
        /// <summary>
        /// The extension for the file
        /// </summary>
        public string Extension { get; private set; }
        
        /// <summary>
        /// Dsecription of the file type
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// EF constructor
        /// </summary>
        protected FileType() { }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="type">Type of file</param>
        /// <param name="extension">Extension</param>
        public FileType(string type, string extension)
        {
            Extension = extension;
            Description = type;
        }
    }
}
