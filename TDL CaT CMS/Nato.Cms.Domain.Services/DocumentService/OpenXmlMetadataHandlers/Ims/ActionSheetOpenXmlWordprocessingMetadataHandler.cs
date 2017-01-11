using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object for an Action Sheet document.
    /// </summary>
    internal class ActionSheetOpenXmlWordprocessingMetadataHandler : ImsOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document for an Action Sheet document.
        /// </summary>
        public ActionSheetOpenXmlWordprocessingMetadataHandler(IOpenXmlMetadataAdapter<WordprocessingDocument> metadataAdapter)
            : base(metadataAdapter)
        {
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
        /// The ActionOfficerName server property of the document.
        /// </summary>
        public string ActionOfficerName
        {
            get { return MetadataAdapter.GetServerProperty("ActionOfficerName"); }
            set { MetadataAdapter.SetServerProperty("ActionOfficerName", value); }
        }

        /// <summary>
        /// The Originator server property of the document.
        /// </summary>
        public string Originator
        {
            get { return MetadataAdapter.GetServerProperty("Originator"); }
            set { MetadataAdapter.SetServerProperty("Originator", value); }
        }

        /// <summary>
        /// The Addressee server property of the document.
        /// </summary>
        public string Addressee
        {
            get { return MetadataAdapter.GetServerProperty("Addressee"); }
            set { MetadataAdapter.SetServerProperty("Addressee", value); }
        }

        /// <summary>
        /// The SeenBy server property of the document.
        /// </summary>
        public string SeenBy
        {
            get { return MetadataAdapter.GetServerProperty("SeenBy"); }
            set { MetadataAdapter.SetServerProperty("SeenBy", value); }
        }

        /// <summary>
        /// The ConcurrenceBy server property of the document.
        /// </summary>
        public string ConcurrenceBy
        {
            get { return MetadataAdapter.GetServerProperty("ConcurrenceBy"); }
            set { MetadataAdapter.SetServerProperty("ConcurrenceBy", value); }
        }

        /// <summary>
        /// The InputFrom server property of the document.
        /// </summary>
        public string InputFrom
        {
            get { return MetadataAdapter.GetServerProperty("InputFrom"); }
            set { MetadataAdapter.SetServerProperty("InputFrom", value); }
        }
    }
}
