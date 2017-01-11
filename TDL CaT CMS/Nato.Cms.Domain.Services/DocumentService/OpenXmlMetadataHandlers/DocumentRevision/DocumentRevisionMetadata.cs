using System;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.DocumentRevision
{
    /// <summary>
    /// Represents metadata shared among all documents that extend from the Document Revision content type.
    /// </summary>
    internal class DocumentRevisionMetadata : OpenXmlPackageMetadataHandler<WordprocessingDocument>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentRevisionMetadata"/> class.
        /// </summary>
        /// <param name="metadataAdapter">Adapter to access / update metadata with.</param>
        public DocumentRevisionMetadata(IOpenXmlMetadataAdapter<WordprocessingDocument> metadataAdapter)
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
        /// Gets or sets the Meeting metadata of a document.
        /// </summary>
        public int Meeting
        {
            get { return Convert.ToInt32(MetadataAdapter.GetServerProperty("Meeting")); }
            set { MetadataAdapter.SetServerProperty("Meeting", value.ToString()); }
        }

        /// <summary>
        /// Gets or sets the Revision metadata of a document.
        /// </summary>
        public int Revision
        {
            get { return Convert.ToInt32(MetadataAdapter.GetServerProperty("Revision")); }
            set { MetadataAdapter.SetServerProperty("Revision", value.ToString()); }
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
        /// Gets or sets the DocumentGroup metadata of a document.
        /// </summary>
        public string Group
        {
            get { return MetadataAdapter.GetServerProperty("DocumentGroup"); }
            set { MetadataAdapter.SetServerProperty("DocumentGroup", value); }
        }
    }
}
