using System;
using System.IO;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.CapabilityTeam
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object for a Change Proposal.
    /// </summary>
    internal class ChangeProposalOpenXmlWordprocessingMetadataHandler
        : CapabilityTeamOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document for a change proposal.
        /// </summary>
        /// <param name="wordprocessingDocument">The change proposal document containing the properties to work with.</param>
        public ChangeProposalOpenXmlWordprocessingMetadataHandler(Stream documentStream, File sharePointFile)
            : base(documentStream, sharePointFile)
        {
        }

        /// <summary>
        /// The ConfigurationItemVersion server property of the document.
        /// </summary>
        public string ConfigurationItemVersion
        {
            get { return ServerProperties["ConfigurationItemVersion"]; }
            set { ServerProperties["ConfigurationItemVersion"] = value; }
        }

        /// <summary>
        /// The CoordinatedImplementation server property of the document.
        /// </summary>
        public bool CoordinatedImplementation
        {
            get { return ServerProperties["CoordinatedImplementation"] == "true"; }
            set { ServerProperties["CoordinatedImplementation"] = value.ToString().ToLower(); }
        }

        /// <summary>
        /// The NatoEffectiveDate server property of the document.
        /// </summary>
        public DateTime? NatoEffectiveDate
        {
            get
            {
                return string.IsNullOrWhiteSpace(ServerProperties["NatoEffectiveDate"])
                    ? (DateTime?)null
                    : DateTime.Parse(ServerProperties["NatoEffectiveDate"]);
            }

            set
            {
                ServerProperties["NatoEffectiveDate"] = value != null
                    ? ((DateTime)value).ToString("s") + "Z"
                    : string.Empty;
            }
        }

        /// <summary>
        /// The NationalCode server property of the document.
        /// </summary>
        public string NationalCode
        {
            get { return ServerProperties["NationalCode"]; }
            set { ServerProperties["NationalCode"] = value; }
        }
    }
}
