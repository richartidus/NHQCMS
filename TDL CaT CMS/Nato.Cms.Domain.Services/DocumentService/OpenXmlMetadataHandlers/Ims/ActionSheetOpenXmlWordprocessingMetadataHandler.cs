using System.IO;
using DocumentFormat.OpenXml.Packaging;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object for an Action Sheet document.
    /// </summary>
    class ActionSheetOpenXmlWordprocessingMetadataHandler : ImsOpenXmlWordprocessingMetadataHandler
    {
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
        /// The Originator server property of the document.
        /// </summary>
        public string Originator
        {
            get { return ServerProperties["Originator"]; }
            set { ServerProperties["Originator"] = value; }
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
        /// The SeenBy server property of the document.
        /// </summary>
        public string SeenBy
        {
            get { return ServerProperties["SeenBy"]; }
            set { ServerProperties["SeenBy"] = value; }
        }

        /// <summary>
        /// The ConcurrenceBy server property of the document.
        /// </summary>
        public string ConcurrenceBy
        {
            get { return ServerProperties["ConcurrenceBy"]; }
            set { ServerProperties["ConcurrenceBy"] = value; }
        }

        /// <summary>
        /// The InputFrom server property of the document.
        /// </summary>
        public string InputFrom
        {
            get { return ServerProperties["InputFrom"]; }
            set { ServerProperties["InputFrom"] = value; }
        }

        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document for an Action Sheet document.
        /// </summary>
        /// <param name="wordprocessingDocument">The document containing the properties to work with.</param>
        public ActionSheetOpenXmlWordprocessingMetadataHandler(Stream documentStream, File sharePointFile)
            : base(documentStream, sharePointFile) { }
    }
}
