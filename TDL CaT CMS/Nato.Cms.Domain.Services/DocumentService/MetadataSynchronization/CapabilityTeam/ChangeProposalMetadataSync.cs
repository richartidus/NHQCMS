using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.CapabilityTeam;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.CapabilityTeam
{
    /// <summary>
    /// Updates metadata between a Change Proposal OpenXML Word Processing document and the CMS data store.
    /// </summary>
    class ChangeProposalMetadataSync : CapabilityTeamMetadataSync<ChangeProposalOpenXmlWordprocessingMetadataHandler>
    {
        /// <summary>
        /// The Change Proposal model the revision is associated with.
        /// </summary>
        private ChangeProposal ChangeProposal
        {
            get { return Revision.Document as ChangeProposal; }
        }

        /// <summary>
        /// Creates a new metadata sync for Change Proposal documents.
        /// </summary>
        /// <param name="changeProposalRevision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        public ChangeProposalMetadataSync(Revision changeProposalRevision, ChangeProposalOpenXmlWordprocessingMetadataHandler xmlHandler)
            : base(changeProposalRevision, xmlHandler) { }

        /// <summary>
        /// Updates metadata between a Change Proposal OpenXML document and the CMS metadata.
        /// </summary>
        protected override void SyncAdditionalMetadata()
        {
            base.SyncAdditionalMetadata();

            var associatedConfigurationItem = ChangeProposal.ConfigurationItem;

            SyncMetadataProperty(associatedConfigurationItem,
                configurationItem => configurationItem.Name,
                openXml => openXml.ConfigurationItemVersion,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SyncMetadataProperty(ChangeProposal,
                changeProposal => changeProposal.CoordinatedImplementationRequired,
                openXml => openXml.CoordinatedImplementation,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SyncMetadataProperty(ChangeProposal,
                changeProposal => changeProposal.NatoEffectiveDate,
                openXml => openXml.NatoEffectiveDate,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);
        }
    }
}
