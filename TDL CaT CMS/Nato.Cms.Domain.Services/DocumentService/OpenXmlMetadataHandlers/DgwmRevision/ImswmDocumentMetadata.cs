using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.DgwmRevision
{
    /// <summary>
    /// Represents metadata within documents of the IMSWM Document content type.
    /// </summary>
    internal class ImswmDocumentMetadata : OpenXmlPackageMetadataHandler<WordprocessingDocument>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImswmDocumentMetadata"/> class.
        /// </summary>
        /// <param name="metadataAdapter">Adapter to access / update metadata with.</param>
        public ImswmDocumentMetadata(IOpenXmlMetadataAdapter<WordprocessingDocument> metadataAdapter)
            : base(metadataAdapter)
        {
        }

        /// <summary>
        /// Gets or sets the DocumentNumber metadata of a document.
        /// </summary>
        public string DocumentNumber
        {
            get { return MetadataAdapter.GetServerProperty("DocumentNumber"); }
            set { MetadataAdapter.SetServerProperty("DocumentNumber", value); }
        }

        /// <summary>
        /// Gets or sets the SilenceProcedure metadata of a document.
        /// </summary>
        public string SilenceProcedure
        {
            get { return MetadataAdapter.GetServerProperty("SilenceProcedure"); }
            set { MetadataAdapter.SetServerProperty("SilenceProcedure", value); }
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
        /// Gets or sets the DowngradeInstructions metadata of a document.
        /// </summary>
        public string DowngradeInstructions
        {
            get { return MetadataAdapter.GetServerProperty("DowngradeInstructions"); }
            set { MetadataAdapter.SetServerProperty("DowngradeInstructions", value); }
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
        /// Gets or sets the DocumentReferences metadata of a document.
        /// </summary>
        public string DocumentReferences
        {
            get { return MetadataAdapter.GetServerProperty("DocumentReferences"); }
            set { MetadataAdapter.SetServerProperty("DocumentReferences", value); }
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
        /// Gets or sets the DocumentEnclosures metadata of a document.
        /// </summary>
        public string DocumentEnclosures
        {
            get { return MetadataAdapter.GetServerProperty("DocumentEnclosures"); }
            set { MetadataAdapter.SetServerProperty("DocumentEnclosures", value); }
        }

        /// <summary>
        /// Gets or sets the DocumentAnnexes metadata of a document.
        /// </summary>
        public string DocumentAnnexes
        {
            get { return MetadataAdapter.GetServerProperty("DocumentAnnexes"); }
            set { MetadataAdapter.SetServerProperty("DocumentAnnexes", value); }
        }

        /// <summary>
        /// Gets or sets the CopyTo metadata of a document.
        /// </summary>
        public string CopyTo
        {
            get { return MetadataAdapter.GetServerProperty("CopyTo"); }
            set { MetadataAdapter.SetServerProperty("CopyTo", value); }
        }
    }
}
