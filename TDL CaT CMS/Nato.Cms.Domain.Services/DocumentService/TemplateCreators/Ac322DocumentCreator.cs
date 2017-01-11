using System.IO;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.Models;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync.Ims;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Creates template streams for new AC/322 documents.
    /// </summary>
    internal class Ac322DocumentCreator : WordprocessingCreator
    {
        /// <summary>
        /// The header logo that will be used on the template.
        /// </summary>
        private readonly ImsHeaderLogo m_headerLogo;

        /// <summary>
        /// Service to use when working with IMS header logos.
        /// </summary>
        private readonly IImsHeaderLogoFileService m_imsHeaderLogoService;

        /// <summary>
        /// Creates a new creator for AC/322 documents.
        /// </summary>
        /// <param name="sharePointContext">SharePoint context to use when working with SharePoint.</param>
        /// <param name="documentModel">Document to use for metadata.</param>
        /// <param name="imsHeaderLogoService">Service to use for IMS header logos.</param>
        public Ac322DocumentCreator(
            ClientContext sharePointContext,
            string contentTypeId,
            NewAc322Details documentModel,
            Revision unpublishedRevision,
            IImsHeaderLogoFileService imsHeaderLogoService)
            : base(sharePointContext, contentTypeId, unpublishedRevision)
        {
            m_imsHeaderLogoService = imsHeaderLogoService;
            m_headerLogo = documentModel.ImsHeaderLogo;
        }

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public override Stream GenerateStream()
        {
            var templateStream = GetTemplate();

            var wordProcessingDocument = WordprocessingDocument.Open(templateStream, true);

            var openXmlMetadataHandler = new Ac322MetadataSync(
                m_unpublishedRevision,
                new Ac322OpenXmlWordprocessingMetadataHandler(new WordprocessingDocumentAdapter(wordProcessingDocument)),
                m_imsHeaderLogoService);
            openXmlMetadataHandler.Sync();

            wordProcessingDocument.Close();

            templateStream.Position = 0;
            return templateStream;
        }
    }
}
