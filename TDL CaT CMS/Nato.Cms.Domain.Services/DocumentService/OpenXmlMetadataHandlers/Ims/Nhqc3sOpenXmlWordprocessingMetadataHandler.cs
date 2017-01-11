using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object for an NHQC3S document.
    /// </summary>
    internal class Nhqc3sOpenXmlWordprocessingMetadataHandler : ImsOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document for an NHQC3S document.
        /// </summary>
        public Nhqc3sOpenXmlWordprocessingMetadataHandler(IOpenXmlMetadataAdapter<WordprocessingDocument> metadataAdapter)
            : base(metadataAdapter)
        {
        }

        /// <summary>
        /// The DocumentNumber server property of the document.
        /// </summary>
        public string DocumentNumber
        {
            get { return MetadataAdapter.GetServerProperty("DocumentNumber"); }
            set { MetadataAdapter.SetServerProperty("DocumentNumber", value); }
        }

        /// <summary>
        /// The DocumentTo server property of the document.
        /// </summary>
        public string DocumentTo
        {
            get { return MetadataAdapter.GetServerProperty("DocumentTo"); }
            set { MetadataAdapter.SetServerProperty("DocumentTo", value); }
        }

        /// <summary>
        /// The DocumentFrom server property of the document.
        /// </summary>
        public string DocumentFrom
        {
            get { return MetadataAdapter.GetServerProperty("DocumentFrom"); }
            set { MetadataAdapter.SetServerProperty("DocumentFrom", value); }
        }

        /// <summary>
        /// The DocumentSubject server property of the document.
        /// </summary>
        public string DocumentSubject
        {
            get { return MetadataAdapter.GetServerProperty("DocumentSubject"); }
            set { MetadataAdapter.SetServerProperty("DocumentSubject", value); }
        }

        /// <summary>
        /// The DocumentReferences server property of the document.
        /// </summary>
        public string DocumentReferences
        {
            get { return MetadataAdapter.GetServerProperty("DocumentReferences"); }
            set { MetadataAdapter.SetServerProperty("DocumentReferences", value); }
        }

        /// <summary>
        /// The SignatureBlock server property of the document.
        /// </summary>
        public string SignatureBlock
        {
            get { return MetadataAdapter.GetServerProperty("SignatureBlock"); }
            set { MetadataAdapter.SetServerProperty("SignatureBlock", value); }
        }

        /// <summary>
        /// The DocumentEnclosures server property of the document.
        /// </summary>
        public string DocumentEnclosures
        {
            get { return MetadataAdapter.GetServerProperty("DocumentEnclosures"); }
            set { MetadataAdapter.SetServerProperty("DocumentEnclosures", value); }
        }

        /// <summary>
        /// The DocumentAttachments server property of the document.
        /// </summary>
        public string DocumentAttachments
        {
            get { return MetadataAdapter.GetServerProperty("DocumentAttachments"); }
            set { MetadataAdapter.SetServerProperty("DocumentAttachments", value); }
        }

        /// <summary>
        /// The CopyTo server property of the document.
        /// </summary>
        public string CopyTo
        {
            get { return MetadataAdapter.GetServerProperty("CopyTo"); }
            set { MetadataAdapter.SetServerProperty("CopyTo", value); }
        }
    }
}
