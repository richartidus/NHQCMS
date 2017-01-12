using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.OpenXmlMetadataHandlers.DgwmRevision;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.OpenXmlMetadataHandlers.DgwmRevision.thing;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Syncs;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Sync.DgwmRevision
{
    /// <summary>
    /// Updates metadata between a AC/322 OpenXML Word Processing document and the CMS data store.
    /// </summary>
    internal class Ac322DocumentSync : BaseMetadataSync<Ac322DocumentMetadata>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentSync"/> class.
        /// </summary>
        /// <param name="ac322Revision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        public Ac322DocumentSync(Revision ac322Revision, Ac322DocumentMetadata xmlHandler)
            : base(ac322Revision, xmlHandler)
        {
        }

        /// <summary>
        /// Gets the AC/322 document model the revision is associated with.
        /// </summary>
        private Ac322Document Ac322Document => Revision.Document as Ac322Document;

        /// <summary>
        /// Updates metadata between an AC/322 OpenXML document and the CMS metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            SetMetadataProperty(
                GetAc322DocumentTypeValue(),
                OpenXmlMetadataHandler,
                openXml => openXml.Ac322DocumentType);

            SyncMetadataProperty(
                Revision,
                revision => revision.DocumentNumberForRevision,
                openXml => openXml.DocumentNumbers,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SetMetadataProperty(
                GetInvitedSuffix(),
                OpenXmlMetadataHandler,
                openXml => openXml.DocumentNumberSuffix);

            SyncMetadataProperty(
                Ac322Document,
                ac322Document => ac322Document.DocumentHeader,
                openXml => openXml.GroupIdentification,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SyncMetadataProperty(
                Ac322Document,
                ac322Document => ac322Document.Title,
                openXml => openXml.DocumentSubject,
                GetMetadataSourcePriority(MetadataSourcePriority.PrioritiseCmsDataStoreProperty, prioritizeCms));

            SetMetadataProperty(
                Ac322Document.FormattedAction(),
                OpenXmlMetadataHandler,
                openXml => openXml.SilenceProcedure);

            SetMetadataProperty(
                Ac322Document.References,
                OpenXmlMetadataHandler,
                openXml => openXml.DocumentReferences);

            SetMetadataProperty(
                Ac322Document.FormattedAnnexes(),
                OpenXmlMetadataHandler,
                openXml => openXml.DocumentAnnexes);

            SetMetadataProperty(
                Ac322Document.FormattedEnclosures(),
                OpenXmlMetadataHandler,
                openXml => openXml.DocumentEnclosures);

            SetMetadataProperty(
                new Ac322AnnexEnclosureHolder(Ac322Document),
                OpenXmlMetadataHandler,
                openXml => openXml.DocumentEnclosureAnnex);

            SetMetadataPropertyIfNull(
                "Note by the Secretary",
                OpenXmlMetadataHandler,
                openXml => openXml.SignatureHeader);

            SetMetadataPropertyIfNull(
                "English",
                OpenXmlMetadataHandler,
                openXml => openXml.OriginalLanguage);

            SetMetadataPropertyIfNull(
                "Insert signature here...",
                OpenXmlMetadataHandler,
                openXml => openXml.SignatureBlock);

            SetMetadataProperty(
                Ac322Document.FormattedActionOfficers(),
                OpenXmlMetadataHandler,
                openXml => openXml.ActionOfficerName);

            SetMetadataProperty(
                Ac322Document.HeaderLogo,
                OpenXmlMetadataHandler,
                openXml => openXml.ImsHeaderLogo);
        }

        /// <summary>
        /// Gets the string to use for
        /// <see cref="Ac322DocumentMetadata.DocumentNumberSuffix"/>.
        /// </summary>
        /// <returns>" (INV)" if document involves invited nations. Blank string otherwise.</returns>
        private string GetInvitedSuffix()
        {
            var invitedSuffix = string.Empty;

            if (Ac322Document.Invited)
            {
                invitedSuffix = " (INV)";
            }

            return invitedSuffix;
        }

        /// <summary>
        /// Gets the type of the AC/322 document.
        /// </summary>
        /// <returns>Type of the AC/322 document</returns>
        private string GetAc322DocumentTypeValue()
        {
            var baseDocument = GetAc322BaseDocument(Ac322Document);
            return EnumHelper.GetValueDisplayName<Ac322DocumentSubType>(baseDocument.SubType);
        }

        /// <summary>
        /// Gets the base document for the AC/322 document.
        /// </summary>
        /// <param name="ac322Document">Document to get the base of.</param>
        /// <returns>Base document for the passed document.</returns>
        private Ac322Document GetAc322BaseDocument(Ac322Document ac322Document)
        {
            if (ac322Document.RelatedDocument == null)
            {
                return ac322Document;
            }
            else
            {
                return GetAc322BaseDocument(ac322Document.RelatedDocument);
            }
        }
    }
}
