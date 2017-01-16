using System.IO;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DgwmRevision;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DgwmRevision;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Creates template streams for new AC/322 documents.
    /// </summary>
    internal class Ac322DocumentCreator : WordprocessingCreator
    {
        /// <summary>
        /// Service to use when working with IMS header logos.
        /// </summary>
        private readonly IImsHeaderLogoFileService _imsHeaderLogoService;

        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentCreator"/> class.
        /// </summary>
        /// <param name="sharePointContext">SharePoint context to use when working with SharePoint.</param>
        /// <param name="contentTypeId">ID of the content type to get the template from in SharePoint.</param>
        /// <param name="unpublishedRevision">Revision to create a document for.</param>
        /// <param name="imsHeaderLogoService">Service to use for IMS header logos.</param>
        public Ac322DocumentCreator(
            ClientContext sharePointContext,
            string contentTypeId,
            Revision unpublishedRevision,
            IImsHeaderLogoFileService imsHeaderLogoService)
            : base(sharePointContext, contentTypeId, unpublishedRevision)
        {
            _imsHeaderLogoService = imsHeaderLogoService;
        }

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public override Stream GenerateStream()
        {
            var templateStream = GetTemplate();

            var wordProcessingDocument = WordprocessingDocument.Open(templateStream, true);

            var documentMetadata = new Ac322DocumentMetadata(
                new WordprocessingDocumentAdapter(wordProcessingDocument, _imsHeaderLogoService));
            var metadataSync = new Ac322DocumentSync(UnpublishedRevision, documentMetadata);
            metadataSync.Sync();

            templateStream.Position = 0;
            return templateStream;
        }
    }
}
