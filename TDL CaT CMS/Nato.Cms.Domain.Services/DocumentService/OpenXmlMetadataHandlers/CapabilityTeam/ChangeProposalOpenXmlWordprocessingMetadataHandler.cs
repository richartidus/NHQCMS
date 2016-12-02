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
        /// Initializes a new instance of the <see cref="ChangeProposalOpenXmlWordprocessingMetadataHandler"/> class.
        /// </summary>
        /// <param name="documentStream">The stream for the document.</param>
        /// <param name="sharePointFile">The sharepoint file for the document.</param>
        public ChangeProposalOpenXmlWordprocessingMetadataHandler(Stream documentStream, File sharePointFile)
            : base(documentStream, sharePointFile)
        {
        }

        /// <summary>
        /// Gets or sets the ConfigurationItemVersion server property of the document.
        /// </summary>
        public string ConfigurationItemVersion
        {
            get { return ServerProperties["ConfigurationItemVersion"]; }
            set { ServerProperties["ConfigurationItemVersion"] = value; }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the CoordinatedImplementation server property of the document.
        /// </summary>
        public bool CoordinatedImplementation
        {
            get { return ServerProperties["CoordinatedImplementation"] == "true"; }
            set { ServerProperties["CoordinatedImplementation"] = value.ToString().ToLower(); }
        }

        /// <summary>
        /// Gets or sets the the NatoEffectiveDate server property of the document.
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
        /// Gets or sets the NationalCode server property of the document.
        /// </summary>
        public string NationalCode
        {
            get { return ServerProperties["NationalCode"]; }
            set { ServerProperties["NationalCode"] = value; }
        }
    }
}
