using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.DgwmRevision
{
    /// <summary>
    /// Represents metadata within documents of the Action Sheet content type.
    /// </summary>
    internal class ActionSheetMetadata : OpenXmlPackageMetadataHandler<WordprocessingDocument>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActionSheetMetadata"/> class.
        /// </summary>
        /// <param name="metadataAdapter">Adapter to access / update metadata with.</param>
        public ActionSheetMetadata(IOpenXmlMetadataAdapter<WordprocessingDocument> metadataAdapter)
            : base(metadataAdapter)
        {
        }

        /// <summary>
        /// Gets or sets the SignatureBlock metadata of a document.
        /// </summary>
        public string SignatureBlock
        {
            get { return MetadataAdapter.GetServerProperty("SignatureBlock"); }
            set { MetadataAdapter.SetServerProperty("SignatureBlock", value); }
        }

        /// <summary>
        /// Gets or sets the ActionOfficerName metadata of a document.
        /// </summary>
        public string ActionOfficerName
        {
            get { return MetadataAdapter.GetServerProperty("ActionOfficerName"); }
            set { MetadataAdapter.SetServerProperty("ActionOfficerName", value); }
        }

        /// <summary>
        /// Gets or sets the Originator metadata of a document.
        /// </summary>
        public string Originator
        {
            get { return MetadataAdapter.GetServerProperty("Originator"); }
            set { MetadataAdapter.SetServerProperty("Originator", value); }
        }

        /// <summary>
        /// Gets or sets the Addressee metadata of a document.
        /// </summary>
        public string Addressee
        {
            get { return MetadataAdapter.GetServerProperty("Addressee"); }
            set { MetadataAdapter.SetServerProperty("Addressee", value); }
        }

        /// <summary>
        /// Gets or sets the SeenBy metadata of a document.
        /// </summary>
        public string SeenBy
        {
            get { return MetadataAdapter.GetServerProperty("SeenBy"); }
            set { MetadataAdapter.SetServerProperty("SeenBy", value); }
        }

        /// <summary>
        /// Gets or sets the ConcurrenceBy metadata of a document.
        /// </summary>
        public string ConcurrenceBy
        {
            get { return MetadataAdapter.GetServerProperty("ConcurrenceBy"); }
            set { MetadataAdapter.SetServerProperty("ConcurrenceBy", value); }
        }

        /// <summary>
        /// Gets or sets the InputFrom metadata of a document.
        /// </summary>
        public string InputFrom
        {
            get { return MetadataAdapter.GetServerProperty("InputFrom"); }
            set { MetadataAdapter.SetServerProperty("InputFrom", value); }
        }
    }
}
