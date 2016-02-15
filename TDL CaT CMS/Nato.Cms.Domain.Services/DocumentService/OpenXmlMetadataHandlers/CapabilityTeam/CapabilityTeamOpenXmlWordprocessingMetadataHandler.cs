using System;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.CapabilityTeam
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object for a Capability Team.
    /// </summary>
    class CapabilityTeamOpenXmlWordprocessingMetadataHandler : BaseOpenXmlWordprocessingMetadataHandler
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
        /// The Meeting server property of the document.
        /// </summary>
        public int Meeting
        {
            get { return Convert.ToInt32(ServerProperties["Meeting"]); }
            set { ServerProperties["Meeting"] = value.ToString(); }
        }

        /// <summary>
        /// The Revision server property of the document.
        /// </summary>
        public int Revision
        {
            get { return Convert.ToInt32(ServerProperties["Revision"]); }
            set { ServerProperties["Revision"] = value.ToString(); }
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
        /// The Group server property of the document.
        /// </summary>
        public string Group
        {
            get { return ServerProperties["DocumentGroup"]; }
            set { ServerProperties["DocumentGroup"] = value; }
        }

        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document for a capability team.
        /// </summary>
        /// <param name="wordprocessingDocument">The capability team document containing the properties to work with.</param>
        public CapabilityTeamOpenXmlWordprocessingMetadataHandler(Stream documentStream, File sharePointFile)
            : base(documentStream, sharePointFile) { }
    }
}
