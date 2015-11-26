using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization
{
    /// <summary>
    /// Updates metadata between a AC/322 OpenXML Word Processing document and the CMS data store.
    /// </summary>
    class Ac322MetadataSync : BaseMetadataSync<Ac322OpenXmlWordprocessingMetadataHandler>
    {
        /// <summary>
        /// The AC/322 document model the revision is associated with.
        /// </summary>
        private Ac322Document Ac322Document
        {
            get { return Revision.Document as Ac322Document; }
        }

        /// <summary>
        /// Creates a new metadata sync for AC/322 documents.
        /// </summary>
        /// <param name="ac322Revision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        public Ac322MetadataSync(Revision ac322Revision, Ac322OpenXmlWordprocessingMetadataHandler xmlHandler)
            : base(ac322Revision, xmlHandler) { }

        /// <summary>
        /// Updates metadata between an AC/322 OpenXML document and the CMS metadata.
        /// </summary>
        protected override void SyncAdditionalMetadata()
        {
            var targetSubstructure = Ac322Document.TargetSubstructure;

            UpdateMetadataProperty(Ac322Document,
                ac322Document => EnumHelper.GetValueDisplayName<Ac322DocumentSubType>(ac322Document.SubType),
                openXml => openXml.Ac322DocumentType,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            UpdateMetadataProperty(Revision,
                revision => revision.DocumentNumberForRevision,
                openXml => openXml.DocumentNumbers,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            UpdateMetadataProperty(targetSubstructure,
                substructure => substructure.Name,
                openXml => openXml.GroupIdentification,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            UpdateMetadataProperty(Ac322Document,
                ac322Document => ac322Document.Title,
                openXml => openXml.DocumentSubject,
                MetadataSourcePriority.PrioritiseDocumentProperty);

            //TODO: Implement this
            //UpdateMetadataProperty(Ac322Document,
            //    ac322Document => "SIGNATURE HEADER",
            //    openXml => openXml.SignatureHeader,
            //    MetadataSourcePriority.PrioritiseDocumentProperty);

            //TODO: Implement this
            //UpdateMetadataProperty(Ac322Document,
            //    ac322Document => "SIGNATURE BLOCK",
            //    openXml => openXml.SignatureBlock,
            //    MetadataSourcePriority.PrioritiseDocumentProperty);

            UpdateMetadataProperty(Ac322Document,
                ac322Document => string.Format("{0} {1}. {2}, {3}",
                    ac322Document.ActionOfficer.NatoRankTitle.Name, ac322Document.ActionOfficer.FirstName[0],
                    ac322Document.ActionOfficer.LastName, ac322Document.ActionOfficer.GetParticipatingEntity().Abbreviation),
                openXml => openXml.ActionOfficerName,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            //TODO: Implement this
            //UpdateMetadataProperty(Ac322Document,
            //    ac322Document => "English",
            //    openXml => openXml.OriginalLanguage,
            //    MetadataSourcePriority.AlwaysCmsDataStoreProperty);
        }
    }
}
