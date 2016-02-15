using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Creates new Documents from a template within SharePoint.
    /// </summary>
    public class WordprocessingCreator : TemplateCreatorBase
    {
        protected readonly Revision m_unpublishedRevision;

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public override Stream GenerateStream()
        {
            var templateStream = GetTemplate();

            var metadataSyncFactory = new WordprocessingMetadataSyncFactory(m_unpublishedRevision, templateStream, null);
            var metadataSync = metadataSyncFactory.GetMetadataSyncForDocumentType();
            metadataSync.Sync();

            templateStream.Position = 0;
            return templateStream;
        }

        /// <summary>
        /// Get a new Document factory.
        /// </summary>
        /// <param name="sharePointContext">The SharePoint context to use in SharePoint operations.</param>
        /// <param name="sharePointContentTypeId">The Content Type of the document within SharePoint.</param>
        public WordprocessingCreator(ClientContext sharePointContext, string sharePointContentTypeId, Revision unpublishedRevision)
            : base(sharePointContext, sharePointContentTypeId)
        {
            m_unpublishedRevision = unpublishedRevision;
        }
    }
}
