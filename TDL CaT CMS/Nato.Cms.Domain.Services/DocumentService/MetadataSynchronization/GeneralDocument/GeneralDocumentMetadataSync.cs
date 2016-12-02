using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers;
using GeneralDoc = Nato.Cms.Domain.Models.GeneralDocument;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.GeneralDocument
{
    /// <summary>
    /// Updates metadata between the CMS data store and an OpenXML document for a <see cref="GeneralDocument"/>.
    /// </summary>
    public class GeneralDocumentMetadataSync : BaseMetadataSync<GeneralDocumentOpenXmlWordprocessingMetadataHandler>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocumentMetadataSync"/> class.
        /// </summary>
        /// <param name="revision">The CMS revision model to be updated.</param>
        /// <param name="handler">The handler to use when updating the OpenXML document.</param>
        public GeneralDocumentMetadataSync(Revision revision, GeneralDocumentOpenXmlWordprocessingMetadataHandler handler)
            : base(revision, handler)
        {
        }

        /// <summary>
        /// Gets the document model the revision is associated with.
        /// </summary>
        private GeneralDoc GeneralDocument
        {
            get { return Revision.Document as GeneralDoc; }
        }

        /// <summary>
        /// Updates metadata between an OpenXML document and the CMS metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            SetMetadataProperty(
                GeneralDocument.Date.Date,
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentDate);
        }
    }
}
