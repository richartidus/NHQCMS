using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DocumentRevision;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DocumentRevision
{
    /// <summary>
    /// Updates metadata between a Information Paper and the CMS data store.
    /// </summary>
    internal class InformationPaperSync
        : DocumentRevisionSync<InformationPaperMetadata>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InformationPaperSync"/> class.
        /// </summary>
        /// <param name="revision">The revision of the document.</param>
        /// <param name="metadataHandler">Handler for the metadata in the document.</param>
        public InformationPaperSync(Revision revision, InformationPaperMetadata metadataHandler)
            : base(revision, metadataHandler)
        {
        }

        /// <summary>
        /// Gets the document model the revision is associated with.
        /// </summary>
        private Paper InformationPaper => Revision.Document as Paper;

        /// <summary>
        /// Updates additional metadata on top of the base class's metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            base.SyncAdditionalMetadata(prioritizeCms);

            SyncMetadataProperty(
                InformationPaper,
                informationPaper => informationPaper.Title,
                handler => handler.Title,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SetMetadataProperty(
                0,
                MetadataHandler,
                handler => handler.TotalPages);
        }
    }
}
