using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DgwmRevision;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DgwmRevision
{
    /// <summary>
    /// Updates metadata between an Action Sheet and the CMS data store.
    /// </summary>
    internal class ActionSheetSync : BaseMetadataSync<ActionSheetMetadata>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActionSheetSync"/> class.
        /// </summary>
        /// <param name="revision">The revision of the document.</param>
        /// <param name="metadataHandler">Handler for the metadata in the document.</param>
        public ActionSheetSync(Revision revision, ActionSheetMetadata metadataHandler)
            : base(revision, metadataHandler)
        {
        }

        /// <summary>
        /// Gets the document model the revision is associated with.
        /// </summary>
        private Ac322Document Ac322Document => Revision.Document as Ac322Document;

        /// <summary>
        /// Updates additional metadata on top of the base class's metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            var documentOriginator = Ac322Document.Originator;

            SetMetadataPropertyIfNull(
                "Insert signature here...",
                MetadataHandler,
                handler => handler.SignatureBlock);

            SetMetadataProperty(
                Ac322Document.FormattedActionOfficers(),
                MetadataHandler,
                handler => handler.ActionOfficerName);

            SyncMetadataProperty(
                documentOriginator,
                originator => originator.Name,
                handler => handler.Originator,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SyncMetadataProperty(
                Ac322Document,
                document => document.Addressee,
                handler => handler.Addressee,
                GetMetadataSourcePriority(MetadataSourcePriority.PrioritiseDocumentProperty, prioritizeCms));

            SetMetadataPropertyIfNull(
                "Insert Seen By here...",
                MetadataHandler,
                handler => handler.SeenBy);

            SetMetadataPropertyIfNull(
                "Insert Concurrence By here...",
                MetadataHandler,
                handler => handler.ConcurrenceBy);

            SetMetadataPropertyIfNull(
                "Insert Input From here...",
                MetadataHandler,
                handler => handler.InputFrom);
        }
    }
}
