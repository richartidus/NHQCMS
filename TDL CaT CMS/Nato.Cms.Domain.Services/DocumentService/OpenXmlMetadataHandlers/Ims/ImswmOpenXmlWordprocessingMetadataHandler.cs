using System.IO;
using DocumentFormat.OpenXml.Packaging;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object for an IMSWM document.
    /// </summary>
    class ImswmOpenXmlWordprocessingMetadataHandler : ImsOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// The DocumentNumber server property of the document.
        /// </summary>
        public string DocumentNumber
        {
            get { return ServerProperties["DocumentNumber"]; }
            set { ServerProperties["DocumentNumber"] = value; }
        }

        /// <summary>
        /// The SilenceProcedure server property of the document.
        /// </summary>
        public string SilenceProcedure
        {
            get { return ServerProperties["SilenceProcedure"]; }
            set { ServerProperties["SilenceProcedure"] = value; }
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
        /// The DowngradeInstructions server property of the document.
        /// </summary>
        public string DowngradeInstructions
        {
            get { return ServerProperties["DowngradeInstructions"]; }
            set { ServerProperties["DowngradeInstructions"] = value; }
        }

        /// <summary>
        /// The Addressee server property of the document.
        /// </summary>
        public string Addressee
        {
            get { return ServerProperties["Addressee"]; }
            set { ServerProperties["Addressee"] = value; }
        }

        /// <summary>
        /// The DocumentReferences server property of the document.
        /// </summary>
        public string DocumentReferences
        {
            get { return ServerProperties["DocumentReferences"]; }
            set { ServerProperties["DocumentReferences"] = value; }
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
        /// The DocumentEnclosures server property of the document.
        /// </summary>
        public string DocumentEnclosures
        {
            get { return ServerProperties["DocumentEnclosures"]; }
            set { ServerProperties["DocumentEnclosures"] = value; }
        }

        /// <summary>
        /// The DocumentAnnexes server property of the document.
        /// </summary>
        public string DocumentAnnexes
        {
            get { return ServerProperties["DocumentAnnexes"]; }
            set { ServerProperties["DocumentAnnexes"] = value; }
        }

        /// <summary>
        /// The CopyTo server property of the document.
        /// </summary>
        public string CopyTo
        {
            get { return ServerProperties["CopyTo"]; }
            set { ServerProperties["CopyTo"] = value; }
        }

        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document for an IMSWM document.
        /// </summary>
        /// <param name="wordprocessingDocument">The document containing the properties to work with.</param>
        public ImswmOpenXmlWordprocessingMetadataHandler(Stream documentStream, File sharePointFile)
            : base(documentStream, sharePointFile) { }
    }
}
