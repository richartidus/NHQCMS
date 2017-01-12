using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.OpenXmlMetadataHandlers.DgwmRevision;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Syncs;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Sync.DgwmRevision
{
    /// <summary>
    /// Updates metadata between a Action Sheet OpenXML Word Processing document and the CMS data store.
    /// </summary>
    internal class ActionSheetSync : BaseMetadataSync<ActionSheetMetadata>
    {
        /// <summary>
        /// Creates a new metadata sync for Action Sheet documents.
        /// </summary>
        /// <param name="ac322Revision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        public ActionSheetSync(
            Revision ac322Revision,
            ActionSheetMetadata xmlHandler)
            : base(ac322Revision, xmlHandler)
        {
        }

        /// <summary>
        /// The document model the revision is associated with.
        /// </summary>
        private Ac322Document Ac322Document
        {
            get { return Revision.Document as Ac322Document; }
        }

        /// <summary>
        /// Updates metadata between an OpenXML document and the CMS metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            var documentOriginator = Ac322Document.Originator;

            SetMetadataPropertyIfNull(
                "Insert signature here...",
                OpenXmlMetadataHandler,
                openXml => openXml.SignatureBlock);

            SetMetadataProperty(
                Ac322Document.FormattedActionOfficers(),
                OpenXmlMetadataHandler,
                openXml => openXml.ActionOfficerName);

            SyncMetadataProperty(
                documentOriginator,
                originator => originator.Name,
                openXml => openXml.Originator,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SyncMetadataProperty(
                Ac322Document,
                document => document.Addressee,
                openXml => openXml.Addressee,
                GetMetadataSourcePriority(MetadataSourcePriority.PrioritiseDocumentProperty, prioritizeCms));

            SetMetadataPropertyIfNull(
                "Insert Seen By here...",
                OpenXmlMetadataHandler,
                openXml => openXml.SeenBy);

            SetMetadataPropertyIfNull(
                "Insert Concurrence By here...",
                OpenXmlMetadataHandler,
                openXml => openXml.ConcurrenceBy);

            SetMetadataPropertyIfNull(
                "Insert Input From here...",
                OpenXmlMetadataHandler,
                openXml => openXml.InputFrom);
        }
    }
}
