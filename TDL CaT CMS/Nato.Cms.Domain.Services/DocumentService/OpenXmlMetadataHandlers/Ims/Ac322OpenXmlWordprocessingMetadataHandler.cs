using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object for an AC/322 document.
    /// </summary>
    internal class Ac322OpenXmlWordprocessingMetadataHandler : ImsOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document for an AC/322 document.
        /// </summary>
        public Ac322OpenXmlWordprocessingMetadataHandler(IOpenXmlMetadataAdapter<WordprocessingDocument> metadataAdapter)
            : base(metadataAdapter)
        {
        }

        /// <summary>
        /// The Ac322DocumentType server property of the document.
        /// </summary>
        public string Ac322DocumentType
        {
            get { return MetadataAdapter.GetServerProperty("Ac322DocumentType"); }
            set { MetadataAdapter.SetServerProperty("Ac322DocumentType", value); }
        }

        /// <summary>
        /// The DocumentNumbers server property of the document.
        /// </summary>
        public string DocumentNumbers
        {
            get { return MetadataAdapter.GetServerProperty("DocumentNumbers"); }
            set { MetadataAdapter.SetServerProperty("DocumentNumbers", value); }
        }

        /// <summary>
        /// The GroupIdentification server property of the document.
        /// </summary>
        public string GroupIdentification
        {
            get { return MetadataAdapter.GetServerProperty("GroupIdentification"); }
            set { MetadataAdapter.SetServerProperty("GroupIdentification", value); }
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
        /// The SignatureHeader server property of the document.
        /// </summary>
        public string SignatureHeader
        {
            get { return MetadataAdapter.GetServerProperty("SignatureHeader"); }
            set { MetadataAdapter.SetServerProperty("SignatureHeader", value); }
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
        /// The OriginalLanguage server property of the document.
        /// </summary>
        public string OriginalLanguage
        {
            get { return MetadataAdapter.GetServerProperty("OriginalLanguage"); }
            set { MetadataAdapter.SetServerProperty("OriginalLanguage", value); }
        }

        /// <summary>
        /// Gets or sets the SilenceProcedure server property of the document.
        /// </summary>
        public string SilenceProcedure
        {
            get { return MetadataAdapter.GetServerProperty("SilenceProcedure"); }
            set { MetadataAdapter.SetServerProperty("SilenceProcedure", value); }
        }

        /// <summary>
        /// Gets or sets the DocumentNumberSuffix server property of the document.
        /// </summary>
        public string DocumentNumberSuffix
        {
            get { return MetadataAdapter.GetServerProperty("DocumentNumberSuffix"); }
            set { MetadataAdapter.SetServerProperty("DocumentNumberSuffix", value); }
        }

        /// <summary>
        /// Gets or sets the DocumentReferences server property of the document.
        /// </summary>
        public string DocumentReferences
        {
            get { return MetadataAdapter.GetServerProperty("DocumentReferences"); }
            set { MetadataAdapter.SetServerProperty("DocumentReferences", value); }
        }

        /// <summary>
        /// Gets or sets the DocumentEnclosures server property of the document.
        /// </summary>
        public string DocumentEnclosures
        {
            get { return MetadataAdapter.GetServerProperty("DocumentEnclosures"); }
            set { MetadataAdapter.SetServerProperty("DocumentEnclosures", value); }
        }

        /// <summary>
        /// Gets or sets the DocumentAnnexes server property of the document.
        /// </summary>
        public string DocumentAnnexes
        {
            get { return MetadataAdapter.GetServerProperty("DocumentAnnexes"); }
            set { MetadataAdapter.SetServerProperty("DocumentAnnexes", value); }
        }
    }
}
