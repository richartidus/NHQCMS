using System.IO;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.CapabilityTeam;
using Nato.Cms.Models.Domain;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers
{
    /// <summary>
    /// Factory to get the relevant OpenXmlWordprocessingMetadataHandler for a document.
    /// </summary>
    static class OpenXmlWordprocessingMetadataHandlerFactory
    {
        /// <summary>
        /// Gets correct metadata handler for a documents type.
        /// </summary>
        /// <param name="document">The CMS database document the handler is for.</param>
        /// <param name="wordprocessingDocument">The OpenXml Word Processing document to update the metadata of.</param>
        /// <returns>Handle for the passed document initialised with the OpenXml document.</returns>
        public static BaseOpenXmlWordprocessingMetadataHandler GetHandlerForDocumentType(
            Document document, Stream stream, File file)
        {
            var handler = default(BaseOpenXmlWordprocessingMetadataHandler);

            if (document is ChangeProposal)
            {
                handler = new ChangeProposalOpenXmlWordprocessingMetadataHandler(stream, file);
            }
            else if (document is CapabilityTeamDocument)
            {
                handler = new CapabilityTeamOpenXmlWordprocessingMetadataHandler(stream, file);
            }
            else
            {
                handler = new BaseOpenXmlWordprocessingMetadataHandler(stream, file);
            }

            return handler;
        }
    }
}
