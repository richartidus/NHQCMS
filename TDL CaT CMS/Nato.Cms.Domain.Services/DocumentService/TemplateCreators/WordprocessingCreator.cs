using System.IO;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Creates new Documents from a template within SharePoint.
    /// </summary>
    public class WordprocessingCreator : TemplateCreatorBase
    {
        /// <summary>
        /// Gets the revision to create a document for.
        /// </summary>
        private readonly Revision _unpublishedRevision;

        /// <summary>
        /// Service to use when working with <see cref="ImsHeaderLogo"/>s.
        /// </summary>
        private readonly IImsHeaderLogoFileService _imsHeaderLogoFileService;

        /// <summary>
        /// Initializes a new instance of the <see cref="WordprocessingCreator"/> class.
        /// </summary>
        /// <param name="sharePointContext">The SharePoint context to use in SharePoint operations.</param>
        /// <param name="sharePointContentTypeId">The Content Type of the document within SharePoint.</param>
        /// <param name="unpublishedRevision">Revision to create a document for.</param>
        /// <param name="imsHeaderLogoFileService">
        /// Service to use when working with <see cref="ImsHeaderLogo"/>s.
        /// </param>
        public WordprocessingCreator(
            ClientContext sharePointContext,
            string sharePointContentTypeId,
            Revision unpublishedRevision,
            IImsHeaderLogoFileService imsHeaderLogoFileService)
            : base(sharePointContext, sharePointContentTypeId)
        {
            _unpublishedRevision = unpublishedRevision;
            _imsHeaderLogoFileService = imsHeaderLogoFileService;
        }

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public override Stream GenerateStream()
        {
            var templateStream = GetTemplate();

            var adapterFactory = new AdapterFactory(templateStream, _imsHeaderLogoFileService);
            var metadataSyncFactory = new MetadataSyncFactory(_unpublishedRevision, adapterFactory.GetAdapter());
            var metadataSync = metadataSyncFactory.GetMetadataSync();
            metadataSync.Sync();

            templateStream.Position = 0;
            return templateStream;
        }
    }
}
