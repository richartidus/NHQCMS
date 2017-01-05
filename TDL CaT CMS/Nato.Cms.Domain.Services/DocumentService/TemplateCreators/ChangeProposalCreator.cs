using System.IO;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Class for creating new Change Proposals.
    /// </summary>
    public class ChangeProposalCreator : WordprocessingCreator
    {
        /// <summary>
        /// Creates a new ChangeProposalCreator.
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

            var metadataSyncFactory = new WordprocessingMetadataSyncFactory(
                m_unpublishedRevision,
                templateStream,
                null,
                null);
            var metadataSync = metadataSyncFactory.GetMetadataSyncForDocumentType();
            metadataSync.Sync();

            templateStream.Position = 0;
            return templateStream;
        }
    }
}
