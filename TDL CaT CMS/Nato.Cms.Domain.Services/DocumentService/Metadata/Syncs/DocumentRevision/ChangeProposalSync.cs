using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DocumentRevision;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DocumentRevision
{
    /// <summary>
    /// Updates metadata between a Change Proposal Document and the CMS data store.
    /// </summary>
    internal class ChangeProposalSync
        : DocumentRevisionSync<ChangeProposalMetadata>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalSync"/> class.
        /// </summary>
        /// <param name="revision">The revision of the document.</param>
        /// <param name="metadataHandler">Handler for the metadata in the document.</param>
        public ChangeProposalSync(Revision revision, ChangeProposalMetadata metadataHandler)
            : base(revision, metadataHandler)
        {
        }

        /// <summary>
        /// Gets the document model the revision is associated with.
        /// </summary>
        private ChangeProposal ChangeProposal => Revision.Document as ChangeProposal;

        /// <summary>
        /// Updates additional metadata on top of the base class's metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            base.SyncAdditionalMetadata(prioritizeCms);

            var associatedConfigurationItem = ChangeProposal.ConfigurationItem;

            SyncMetadataProperty(
                associatedConfigurationItem,
                configurationItem => configurationItem.Name,
                handler => handler.ConfigurationItemVersion,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SyncMetadataProperty(
                ChangeProposal,
                changeProposal => changeProposal.CoordinatedImplementationRequired,
                handler => handler.CoordinatedImplementation,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SyncMetadataProperty(
                ChangeProposal,
                changeProposal => changeProposal.NatoEffectiveDate,
                handler => handler.NatoEffectiveDate,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SyncMetadataProperty(
                ChangeProposal,
                changeProposal => changeProposal.NationalCode,
                handler => handler.NationalCode,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SyncMetadataProperty(
                ChangeProposal,
                changeProposal => changeProposal.Title,
                handler => handler.Title,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SetMetadataProperty(
                ChangeProposal,
                MetadataHandler,
                handler => handler.AssociatedChangeProposals);

            SetMetadataProperty(
                ChangeProposal,
                MetadataHandler,
                handler => handler.Movements);

            SetMetadataProperty(
                ChangeProposal.ConfigurationItem,
                MetadataHandler,
                handler => handler.ConfigurationItemType);

            SetMetadataProperty(
                0,
                MetadataHandler,
                handler => handler.TotalPages);
        }
    }
}
