namespace Nato.Cms.Models.Domain
{
    public class ImsHeaderLogo : DataStoreEntityBase
    {
        /// <summary>
        /// The name for the header which will be shown in drop-down lists.
        /// </summary>
        public string DisplayName { get; set; }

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
