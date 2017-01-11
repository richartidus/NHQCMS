using System;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.CapabilityTeam
{
    /// <summary>
    /// Class for working with metadata in an OpenXmlWordprocessing object for a Capability Team.
    /// </summary>
    internal class CapabilityTeamOpenXmlWordprocessingMetadataHandler : OpenXmlPackageMetadataHandler<WordprocessingDocument>
    {
        /// <summary>
        /// Creates a new handler to work with properties within an OpenXML word processing document for a capability team.
        /// </summary>
        public CapabilityTeamOpenXmlWordprocessingMetadataHandler(IOpenXmlMetadataAdapter<WordprocessingDocument> metadataAdapter)
            : base(metadataAdapter)
        {
        }

        /// <summary>
        /// The DocumentNumber server property of the document.
        /// </summary>
        public string DocumentNumber
        {
            get { return MetadataAdapter.GetServerProperty("DocumentNumber"); }
            set { MetadataAdapter.SetServerProperty("DocumentNumber", value); }
        }

        /// <summary>
        /// The Meeting server property of the document.
        /// </summary>
        public int Meeting
        {
            get { return Convert.ToInt32(MetadataAdapter.GetServerProperty("Meeting")); }
            set { MetadataAdapter.SetServerProperty("Meeting", value.ToString()); }
        }

        /// <summary>
        /// The Revision server property of the document.
        /// </summary>
        public int Revision
        {
            get { return Convert.ToInt32(MetadataAdapter.GetServerProperty("Revision")); }
            set { MetadataAdapter.SetServerProperty("Revision", value.ToString()); }
        }

        /// <summary>
        /// The Originator server property of the document.
        /// </summary>
        public string Originator
        {
            get { return MetadataAdapter.GetServerProperty("Originator"); }
            set { MetadataAdapter.SetServerProperty("Originator", value); }
        }

        /// <summary>
        /// The Group server property of the document.
        /// </summary>
        public string Group
        {
            get { return MetadataAdapter.GetServerProperty("DocumentGroup"); }
            set { MetadataAdapter.SetServerProperty("DocumentGroup", value); }
        }
    }
}
