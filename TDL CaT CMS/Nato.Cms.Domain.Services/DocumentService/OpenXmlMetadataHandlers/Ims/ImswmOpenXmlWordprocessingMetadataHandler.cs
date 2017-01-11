using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object for an IMSWM document.
    /// </summary>
    internal class ImswmOpenXmlWordprocessingMetadataHandler : ImsOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document for an IMSWM document.
        /// </summary>
        public ImswmOpenXmlWordprocessingMetadataHandler(IOpenXmlMetadataAdapter<WordprocessingDocument> metadataAdapter)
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
        /// The SilenceProcedure server property of the document.
        /// </summary>
        public string SilenceProcedure
        {
            get { return MetadataAdapter.GetServerProperty("SilenceProcedure"); }
            set { MetadataAdapter.SetServerProperty("SilenceProcedure", value); }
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
        /// The DowngradeInstructions server property of the document.
        /// </summary>
        public string DowngradeInstructions
        {
            get { return MetadataAdapter.GetServerProperty("DowngradeInstructions"); }
            set { MetadataAdapter.SetServerProperty("DowngradeInstructions", value); }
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
        /// The DocumentAnnexes server property of the document.
        /// </summary>
        public string DocumentAnnexes
        {
            get { return MetadataAdapter.GetServerProperty("DocumentAnnexes"); }
            set { MetadataAdapter.SetServerProperty("DocumentAnnexes", value); }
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
