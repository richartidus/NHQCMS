using System.IO;
using DocumentFormat.OpenXml.Packaging;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object for an NHQC3S document.
    /// </summary>
    class Nhqc3sOpenXmlWordprocessingMetadataHandler : ImsOpenXmlWordprocessingMetadataHandler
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
        /// The DocumentTo server property of the document.
        /// </summary>
        public string DocumentTo
        {
            get { return ServerProperties["DocumentTo"]; }
            set { ServerProperties["DocumentTo"] = value; }
        }

        /// <summary>
        /// The DocumentFrom server property of the document.
        /// </summary>
        public string DocumentFrom
        {
            get { return ServerProperties["DocumentFrom"]; }
            set { ServerProperties["DocumentFrom"] = value; }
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
        /// The DocumentAttachments server property of the document.
        /// </summary>
        public string DocumentAttachments
        {
            get { return ServerProperties["DocumentAttachments"]; }
            set { ServerProperties["DocumentAttachments"] = value; }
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
        /// Creates a new handler to work with properties within an OpenXML word processing document for an NHQC3S document.
        /// </summary>
        /// <param name="wordprocessingDocument">The document containing the properties to work with.</param>
        public Nhqc3sOpenXmlWordprocessingMetadataHandler(Stream documentStream, File sharePointFile)
            : base(documentStream, sharePointFile) { }
    }
}
