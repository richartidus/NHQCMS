using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DgwmRevision;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using System.Linq;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DgwmRevision
{
    /// <summary>
    /// Updates metadata between an IMSTAM Document and the CMS data store.
    /// </summary>
    internal class ImstamDocumentSync : BaseMetadataSync<ImstamDocumentMetadata>
    {
        /// <summary>
        /// Service for managing global roles.
        /// </summary>
        private INhqc3sGlobalRoleService _nhqc3sGlobalRoleService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImstamDocumentSync"/> class.
        /// </summary>
        /// <param name="revision">The revision of the document.</param>
        /// <param name="metadataHandler">Handler for the metadata in the document.</param>
        public ImstamDocumentSync(Revision revision, ImstamDocumentMetadata metadataHandler)
            : base(revision, metadataHandler)
        {
        }

        /// <summary>
        /// Gets the document model the revision is associated with.
        /// </summary>
        private ImstamDocument ImstamDocument => Revision.Document as ImstamDocument;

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

            SetMetadataProperty(
                ImstamDocument.FormattedActionOfficers(),
                MetadataHandler,
                handler => handler.ActionOfficerName);

            SyncMetadataProperty(
                ImstamDocument,
                document => document.Addressee,
                handler => handler.Addressee,
                GetMetadataSourcePriority(MetadataSourcePriority.PrioritiseCmsDataStoreProperty, prioritizeCms));

            SetMetadataPropertyIfNull(
                "Insert document references here...",
                MetadataHandler,
                handler => handler.DocumentReferences);

            SetMetadataPropertyIfNull(
                GetSignatureBlock(),
                MetadataHandler,
                handler => handler.SignatureBlock);

            SetMetadataPropertyIfNull(
                "Insert document enclosures here...",
                MetadataHandler,
                handler => handler.DocumentEnclosures);

            SetMetadataPropertyIfNull(
                "Insert document annexes here...",
                MetadataHandler,
                handler => handler.DocumentAnnexes);

            SetMetadataPropertyIfNull(
                "Insert Copy To here...",
                MetadataHandler,
                handler => handler.CopyTo);
        }

        /// <summary>
        /// Gets a SignatureBlock string.
        /// </summary>
        /// <returns>String to display in the SignatureBlock.</returns>
        protected string GetSignatureBlock()
        {
            var signature = "Insert signature here...";
            var globalRole = ImstamDocument.GlobalRoles.FirstOrDefault(role => role.Role == GlobalRole.Director);

            if (globalRole != null)
            {
                signature = $"{globalRole.User.FirstName.Substring(0, 1).ToUpper()}. {globalRole.User.LastName.ToUpper()}";
            }

            return signature;
        }
    }
}
