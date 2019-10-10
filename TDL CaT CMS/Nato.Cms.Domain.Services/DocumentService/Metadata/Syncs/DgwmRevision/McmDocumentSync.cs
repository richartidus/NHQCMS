using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DgwmRevision;
using System.Linq;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DgwmRevision
{
    /// <summary>
    /// Updates metadata between an MCM Document and the CMS data store.
    /// </summary>
    internal class McmDocumentSync : BaseMetadataSync<McmDocumentMetadata>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="McmDocumentSync"/> class.
        /// </summary>
        /// <param name="revision">The revision of the document.</param>
        /// <param name="metadataHandler">Handler for the metadata in the document.</param>
        public McmDocumentSync(Revision revision, McmDocumentMetadata metadataHandler)
            : base(revision, metadataHandler)
        {
        }

        /// <summary>
        /// Gets the document model the revision is associated with.
        /// </summary>
        private McmDocument McmDocument => Revision.Document as McmDocument;

        /// <summary>
        /// Updates additional metadata on top of the base class's metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            SyncMetadataProperty(
                Revision,
                revision => revision.DocumentNumber,
                handler => handler.DocumentNumber,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SetMetadataPropertyIfNull(
                "Insert document references here...",
                MetadataHandler,
                handler => handler.DocumentReferences);

            SetMetadataProperty(
                GetSignatureBlock(),
                MetadataHandler,
                handler => handler.SignatureBlock);

            SetMetadataPropertyIfNull(
                "Insert document annexes here...",
                MetadataHandler,
                handler => handler.DocumentAnnexes);

            SetMetadataPropertyIfNull(
                "Insert document enclosures here...",
                MetadataHandler,
                handler => handler.DocumentEnclosures);

            SetMetadataPropertyIfNull(
                "Insert Copy To here...",
                MetadataHandler,
                handler => handler.CopyTo);

            SetMetadataProperty(
                McmDocument.FormattedActionOfficers(),
                MetadataHandler,
                handler => handler.ActionOfficerName);
        }

        /// <summary>
        /// Gets a SignatureBlock string.
        /// </summary>
        /// <returns>String to display in the SignatureBlock.</returns>
        protected string GetSignatureBlock()
        {
            var signature = "Insert signature here...";
            var globalRole = McmDocument.GlobalRoles.FirstOrDefault(role => role.Role == GlobalRole.Dgims);

            if (globalRole != null)
            {
                signature = $"{globalRole.User.FirstName.Substring(0, 1).ToUpper()}, {globalRole.User.LastName.ToUpper()}\n{globalRole.User.NatoRankTitle}, {globalRole.User.MilitaryService.Name}\nDirector General\nInternational Military Staff";
            }

            return signature;
        }
    }
}
