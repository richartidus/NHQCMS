using System;
using System.IO;
using Nato.Cms.Domain.Models;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordProcessing object for a <see cref="GeneralDocument"/>.
    /// </summary>
    public class GeneralDocumentOpenXmlWordprocessingMetadataHandler
        : BaseOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocumentOpenXmlWordprocessingMetadataHandler"/> class.
        /// </summary>
        /// <param name="stream">Stream for the document.</param>
        /// <param name="file">Sharepoint that is being handled.</param>
        public GeneralDocumentOpenXmlWordprocessingMetadataHandler(Stream stream, File file)
            : base(stream, file)
        {
        }

        /// <summary>
        /// Gets or sets the DocumentNumber server property of the document.
        /// </summary>
        public string DocumentNumber
        {
            get { return ServerProperties["DocumentNumber"]; }
            set { ServerProperties["DocumentNumber"] = value; }
        }

        /// <summary>
        ///  Gets or sets the Meeting server property of the document.
        /// </summary>
        public int Meeting
        {
            get { return Convert.ToInt32(ServerProperties["Meeting"]); }
            set { ServerProperties["Meeting"] = value.ToString(); }
        }

        /// <summary>
        ///  Gets or sets the Revision server property of the document.
        /// </summary>
        public int Revision
        {
            get { return Convert.ToInt32(ServerProperties["Revision"]); }
            set { ServerProperties["Revision"] = value.ToString(); }
        }

        /// <summary>
        ///  Gets or sets the Originator server property of the document.
        /// </summary>
        public string Originator
        {
            get { return ServerProperties["Originator"]; }
            set { ServerProperties["Originator"] = value; }
        }

        /// <summary>
        ///  Gets or sets the Group server property of the document.
        /// </summary>
        public string Group
        {
            get { return ServerProperties["DocumentGroup"]; }
            set { ServerProperties["DocumentGroup"] = value; }
        }
    }
}
