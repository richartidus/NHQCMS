using System;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;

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
        public ChangeProposalOpenXmlWordprocessingMetadataHandler(IOpenXmlMetadataAdapter<WordprocessingDocument> metadataAdapter)
            : base(metadataAdapter)
        {
        }

        /// <summary>
        /// Gets or sets the ConfigurationItemVersion server property of the document.
        /// </summary>
        public string ConfigurationItemVersion
        {
            get { return MetadataAdapter.GetServerProperty("ConfigurationItemVersion"); }
            set { MetadataAdapter.SetServerProperty("ConfigurationItemVersion", value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the CoordinatedImplementation server property of the document.
        /// </summary>
        public bool CoordinatedImplementation
        {
            get { return MetadataAdapter.GetServerProperty("CoordinatedImplementation") == "true"; }
            set { MetadataAdapter.SetServerProperty("CoordinatedImplementation", value.ToString().ToLower()); }
        }

        /// <summary>
        /// Gets or sets the the NatoEffectiveDate server property of the document.
        /// </summary>
        public DateTime? NatoEffectiveDate
        {
            get
            {
                return string.IsNullOrWhiteSpace(MetadataAdapter.GetServerProperty("NatoEffectiveDate"))
                    ? (DateTime?)null
                    : DateTime.Parse(MetadataAdapter.GetServerProperty("NatoEffectiveDate"));
            }

            set
            {
                var dateTimeString = value != null
                    ? ((DateTime)value).ToString("s") + "Z"
                    : string.Empty;

                MetadataAdapter.SetServerProperty("NatoEffectiveDate", dateTimeString);
            }
        }

        /// <summary>
        /// Gets or sets the NationalCode server property of the document.
        /// </summary>
        public string NationalCode
        {
            get { return MetadataAdapter.GetServerProperty("NationalCode"); }
            set { MetadataAdapter.SetServerProperty("NationalCode", value); }
        }
    }
}
