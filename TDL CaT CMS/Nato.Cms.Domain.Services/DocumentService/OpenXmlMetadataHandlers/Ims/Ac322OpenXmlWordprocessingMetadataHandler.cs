using System.IO;
using File = Microsoft.SharePoint.Client.File;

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
        public Ac322OpenXmlWordprocessingMetadataHandler(Stream documentStream, File sharePointFile)
            : base(documentStream, sharePointFile)
        {
        }

        /// <summary>
        /// The Ac322DocumentType server property of the document.
        /// </summary>
        public string Ac322DocumentType
        {
            get { return ServerProperties["Ac322DocumentType"]; }
            set { ServerProperties["Ac322DocumentType"] = value; }
        }

        /// <summary>
        /// The DocumentNumbers server property of the document.
        /// </summary>
        public string DocumentNumbers
        {
            get { return ServerProperties["DocumentNumbers"]; }
            set { ServerProperties["DocumentNumbers"] = value; }
        }

        /// <summary>
        /// The GroupIdentification server property of the document.
        /// </summary>
        public string GroupIdentification
        {
            get { return ServerProperties["GroupIdentification"]; }
            set { ServerProperties["GroupIdentification"] = value; }
        }

        /// <summary>
        /// The DocumentSubject server property of the document.
        /// </summary>
        public string DocumentSubject
        {
            get { return ServerProperties["DocumentSubject"]; }
            set { ServerProperties["DocumentSubject"] = value; }
        }

        /// <summary>
        /// The SignatureHeader server property of the document.
        /// </summary>
        public string SignatureHeader
        {
            get { return ServerProperties["SignatureHeader"]; }
            set { ServerProperties["SignatureHeader"] = value; }
        }

        /// <summary>
        /// The SignatureBlock server property of the document.
        /// </summary>
        public string SignatureBlock
        {
            get { return ServerProperties["SignatureBlock"]; }
            set { ServerProperties["SignatureBlock"] = value; }
        }

        /// <summary>
        /// The ActionOfficerName server property of the document.
        /// </summary>
        public string ActionOfficerName
        {
            get { return ServerProperties["ActionOfficerName"]; }
            set { ServerProperties["ActionOfficerName"] = value; }
        }

        /// <summary>
        /// The OriginalLanguage server property of the document.
        /// </summary>
        public string OriginalLanguage
        {
            get { return ServerProperties["OriginalLanguage"]; }
            set { ServerProperties["OriginalLanguage"] = value; }
        }

        /// <summary>
        /// Gets or sets the SilenceProcedure server property of the document.
        /// </summary>
        public string SilenceProcedure
        {
            get { return ServerProperties["SilenceProcedure"]; }
            set { ServerProperties["SilenceProcedure"] = value; }
        }

        /// <summary>
        /// Gets or sets the DocumentNumberSuffix server property of the document.
        /// </summary>
        public string DocumentNumberSuffix
        {
            get { return ServerProperties["DocumentNumberSuffix"]; }
            set { ServerProperties["DocumentNumberSuffix"] = value; }
        }

        /// <summary>
        /// Gets or sets the DocumentReferences server property of the document.
        /// </summary>
        public string DocumentReferences
        {
            get { return ServerProperties["DocumentReferences"]; }
            set { ServerProperties["DocumentReferences"] = value; }
        }

        /// <summary>
        /// Gets or sets the DocumentEnclosures server property of the document.
        /// </summary>
        public string DocumentEnclosures
        {
            get { return ServerProperties["DocumentEnclosures"]; }
            set { ServerProperties["DocumentEnclosures"] = value; }
        }

        /// <summary>
        /// Gets or sets the DocumentAnnexes server property of the document.
        /// </summary>
        public string DocumentAnnexes
        {
            get { return ServerProperties["DocumentAnnexes"]; }
            set { ServerProperties["DocumentAnnexes"] = value; }
        }
    }
}
