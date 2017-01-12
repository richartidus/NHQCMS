using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.DocumentRevision;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync.CapabilityTeam
{
    /// <summary>
    /// Updates metadata between a Change Proposal OpenXML Word Processing document and the CMS data store.
    /// </summary>
    internal class ChangeProposalMetadataSync
        : CapabilityTeamMetadataSync<ChangeProposalMetadata>
    {
        /// <summary>
        /// Creates a new metadata sync for Change Proposal documents.
        /// </summary>
        /// <param name="changeProposalRevision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        public ChangeProposalMetadataSync(
            Revision changeProposalRevision,
            ChangeProposalMetadata xmlHandler)
            : base(changeProposalRevision, xmlHandler)
        {
        }

        /// <summary>
        /// The Change Proposal model the revision is associated with.
        /// </summary>
        private ChangeProposal ChangeProposal
        {
            get { return Revision.Document as ChangeProposal; }
        }

        /// <summary>
        /// Updates metadata between a Change Proposal OpenXML document and the CMS metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            base.SyncAdditionalMetadata();

            var associatedConfigurationItem = ChangeProposal.ConfigurationItem;

            SyncMetadataProperty(
                associatedConfigurationItem,
                configurationItem => configurationItem.Name,
                openXml => openXml.ConfigurationItemVersion,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SyncMetadataProperty(
                ChangeProposal,
                changeProposal => changeProposal.CoordinatedImplementationRequired,
                openXml => openXml.CoordinatedImplementation,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SyncMetadataProperty(
                ChangeProposal,
                changeProposal => changeProposal.NatoEffectiveDate,
                openXml => openXml.NatoEffectiveDate,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SetMetadataProperty(
                ChangeProposal,
                OpenXmlMetadataHandler,
                openXml => openXml.AssociatedChangeProposals);

            SetMetadataProperty(
                ChangeProposal,
                OpenXmlMetadataHandler,
                openXml => openXml.Movements);

            SetMetadataProperty(
                1,
                OpenXmlMetadataHandler,
                openXml => openXml.TotalPages);
        }
    }
}
