namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represent an IMS header logo choice for use in document generation when using a template.
    /// </summary>
    public class ImsHeaderLogo : DataStoreEntityBase
    {
        /// <summary>
        /// The name for the header which will be shown in drop-down lists.
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// The ID of the ImsDocumentType associated with this logo.
        /// Needed for EF mappings; should not be used in code.
        /// </summary>
        public int ImsDocumentTypeId { get; set; }

        /// <summary>
        /// The IMS document type the logo is for.
        /// </summary>
        public virtual ImsDocumentType ImsDocumentType { get; set; }

        /// <summary>
        /// The file name of the image file containing the header on the file system.
        /// </summary>
        public string ImageFileName { get; set; }
    }
}
