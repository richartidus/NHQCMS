using System.IO;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Creates new Documents from a template within SharePoint.
    /// </summary>
    public class WordprocessingCreator : TemplateCreatorBase
    {
        protected readonly Revision m_unpublishedRevision;

        /// <summary>
        /// Get a new Document factory.
        /// </summary>
        /// <param name="sharePointContext">The SharePoint context to use in SharePoint operations.</param>
        /// <param name="sharePointContentTypeId">The Content Type of the document within SharePoint.</param>
        public WordprocessingCreator(
            ClientContext sharePointContext,
            string sharePointContentTypeId,
            Revision unpublishedRevision)
            : base(sharePointContext, sharePointContentTypeId)
        {
            m_unpublishedRevision = unpublishedRevision;
        }

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public override Stream GenerateStream()
        {
            var templateStream = GetTemplate();

            var adapterFactory = new AdapterFactory(templateStream, null);
            var metadataSyncFactory = new MetadataSyncFactory(m_unpublishedRevision, adapterFactory);
            var metadataSync = metadataSyncFactory.GetMetadataSyncForDocumentType();
            metadataSync.Sync();

            templateStream.Position = 0;
            return templateStream;
        }
    }
}
