using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.DgwmRevision
{
    /// <summary>
    /// Represents metadata within documents of the NHQC3S Document content type.
    /// </summary>
    internal class Nhqc3sDocumentMetadata : OpenXmlPackageMetadataHandler<WordprocessingDocument>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentMetadata"/> class.
        /// </summary>
        /// <param name="metadataAdapter">Adapter to access / update metadata with.</param>
        public Nhqc3sDocumentMetadata(IOpenXmlMetadataAdapter<WordprocessingDocument> metadataAdapter)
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
        /// Gets or sets the DocumentTo metadata of a document.
        /// </summary>
        public string DocumentTo
        {
            get { return MetadataAdapter.GetServerProperty("DocumentTo"); }
            set { MetadataAdapter.SetServerProperty("DocumentTo", value); }
        }

        /// <summary>
        /// Gets or sets the DocumentFrom metadata of a document.
        /// </summary>
        public string DocumentFrom
        {
            get { return MetadataAdapter.GetServerProperty("DocumentFrom"); }
            set { MetadataAdapter.SetServerProperty("DocumentFrom", value); }
        }

        /// <summary>
        /// Gets or sets the DocumentSubject metadata of a document.
        /// </summary>
        public string DocumentSubject
        {
            get { return MetadataAdapter.GetServerProperty("DocumentSubject"); }
            set { MetadataAdapter.SetServerProperty("DocumentSubject", value); }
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
        /// Gets or sets the DocumentAttachments metadata of a document.
        /// </summary>
        public string DocumentAttachments
        {
            get { return MetadataAdapter.GetServerProperty("DocumentAttachments"); }
            set { MetadataAdapter.SetServerProperty("DocumentAttachments", value); }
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
