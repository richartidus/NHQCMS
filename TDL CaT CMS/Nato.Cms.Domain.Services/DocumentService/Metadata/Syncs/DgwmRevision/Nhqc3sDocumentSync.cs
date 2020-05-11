using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DgwmRevision;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DgwmRevision
{
    /// <summary>
    /// Updates metadata between nhqc3s Document and the CMS data store.
    /// </summary>
    internal class Nhqc3sDocumentSync : BaseMetadataSync<Nhqc3sDocumentMetadata>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentSync"/> class.
        /// </summary>
        /// <param name="revision">The revision of the document.</param>
        /// <param name="metadataHandler">Handler for the metadata in the document.</param>
        public Nhqc3sDocumentSync(Revision revision, Nhqc3sDocumentMetadata metadataHandler)
            : base(revision, metadataHandler)
        {
        }

        /// <summary>
        /// Gets the document model the revision is associated with.
        /// </summary>
        private Nhqc3sDocument Nhqc3sDocument => Revision.Document as Nhqc3sDocument;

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
                "Insert Document To here...",
                MetadataHandler,
                handler => handler.DocumentTo);

            SetMetadataPropertyIfNull(
                "Insert Document From here...",
                MetadataHandler,
                handler => handler.DocumentFrom);

            SyncMetadataProperty(
                Nhqc3sDocument,
                ac322Document => ac322Document.Title,
                handler => handler.DocumentSubject,
                GetMetadataSourcePriority(MetadataSourcePriority.PrioritiseDocumentProperty, prioritizeCms));

            SetMetadataPropertyIfNull(
                "Insert document references here...",
                MetadataHandler,
                handler => handler.DocumentReferences);

            SetMetadataProperty(
                GetSignatureBlock(),
                MetadataHandler,
                handler => handler.SignatureBlock);

            SetMetadataPropertyIfNull(
                "Insert signature here...",
                MetadataHandler,
                handler => handler.SignatureBlock);

            SetMetadataPropertyIfNull(
                "Insert document enclosures here...",
                MetadataHandler,
                handler => handler.DocumentEnclosures);

            SetMetadataPropertyIfNull(
                "Insert document attachments here...",
                MetadataHandler,
                handler => handler.DocumentAttachments);

            SetMetadataPropertyIfNull(
                "Insert Copy To here...",
                MetadataHandler,
                handler => handler.CopyTo);
        }

        /// <summary>
        /// Gets the SignatureBlock string.
        /// </summary>
        /// <returns>String to display in the SignatureBlock.</returns>
        protected string GetSignatureBlock()
        {
            var signatory = Nhqc3sDocument.Branch.BranchHead;
            var signatureBlock = string.Empty;

            if (signatory != null)
            {
                signatureBlock = signatory.FirstName.Substring(0, 1).ToUpper()
                        + ". "
                        + signatory.LastName.ToUpper()
                        + "\n";

                if (signatory.MilitaryService != null)
                {
                    signatureBlock += signatory.NatoRankTitle
                        + ", "
                        + signatory.Nationality
                        + " "
                        + signatory.MilitaryService.Name;
                }
                else
                {
                    signatureBlock += signatory.Nationality
                        + " Civ";
                }

                signatureBlock += "\n"
                    + signatory.Position;
            }

            return signatureBlock;
        }
    }
}
