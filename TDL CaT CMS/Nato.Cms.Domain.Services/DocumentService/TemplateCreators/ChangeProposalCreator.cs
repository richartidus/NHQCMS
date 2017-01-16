using System.IO;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DocumentRevision;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DocumentRevision;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Class for creating new Change Proposals.
    /// </summary>
    public class ChangeProposalCreator : WordprocessingCreator
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalCreator"/> class.
        /// </summary>
        /// <param name="sharePointContext">Context to use when communicating with SharePoint.</param>
        /// <param name="unpublishedRevision">Data to use when creating the Change Proposal.</param>
        public ChangeProposalCreator(ClientContext sharePointContext, Revision unpublishedRevision)
            : base(sharePointContext, ChangeProposalContentType.CONTENT_TYPE_ID, unpublishedRevision)
        {
        }

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public override Stream GenerateStream()
        {
            var templateStream = GetTemplate();

            var wordProcessingDocument = WordprocessingDocument.Open(templateStream, true);

            var documentMetadata = new ChangeProposalMetadata(
                new WordprocessingDocumentAdapter(wordProcessingDocument, null));
            var metadataSync = new ChangeProposalSync(UnpublishedRevision, documentMetadata);
            metadataSync.Sync();

            templateStream.Position = 0;
            return templateStream;
        }
    }
}
