using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DocumentRevision;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DocumentRevision
{
    /// <summary>
    /// Updates metadata between an capability team document and the CMS data store.
    /// </summary>
    /// <typeparam name="TMetadataHandler">
    /// The type of capability team metadata handler for the OpenXML document.
    /// </typeparam>
    internal class CommentSheetSync<TMetadataHandler> : DocumentRevisionSync<TMetadataHandler>
        where TMetadataHandler : CommentSheetMetadata
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CommentSheetSync{TMetadataHandler}"/> class.
        /// </summary>
        /// <param name="revision">The revision of the document.</param>
        /// <param name="metadataHandler">Handler for the metadata in the document.</param>
        public CommentSheetSync(Revision revision, TMetadataHandler metadataHandler)
            : base(revision, metadataHandler)
        {
        }

        /// <summary>
        /// Gets the document model the revision is associated with.
        /// </summary>
        private CommentSheet CommentSheet => Revision.Document as CommentSheet;

        /// <summary>
        /// Updates metadata related to all Capability Team documents.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        /// <remarks>
        /// If overridden by implementations to add more metadata ensure base.SyncAdditionalMetadata() is called.
        /// </remarks>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            base.SyncAdditionalMetadata(prioritizeCms);

            SetMetadataProperty(
                CommentSheet.ChangeProposal?.ConfigurationItem,
                MetadataHandler,
                handler => handler.ConfigurationItemType);
        }
    }
}
