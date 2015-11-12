using System;
using Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.CapabilityTeamDocumentMappers;
using Nato.Cms.Models.Domain;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers
{
    /// <summary>
    /// Factory class that gets the correct SharePoint metadata mapper for a document type.
    /// </summary>
    static class SharePointMetadataMapperFactory
    {
        /// <summary>
        /// Returns the required mapper for the type of document.
        /// </summary>
        /// <param name="type">The type of document that is stored in SharePoint.</param>
        /// <param name="sharePointFile">The file to update the metadata of in SharePoint.</param>
        /// <returns>Relevant mapper to update metadata of the document type.</returns>
        public static ISharePointMetadataMapper GetMapperForDocumentType(DocumentType type, File sharePointFile)
        {
            var mapper = default(ISharePointMetadataMapper);

            switch (type.Name)
            {
                case "Working Paper":
                    mapper = new WorkingPaperMetadataMapper(sharePointFile);
                    break;
                case "Change Proposal":
                    mapper = new ChangeProposalMetadataMapper(sharePointFile);
                    break;
                default:
                    throw new NotImplementedException(string.Format(
                        "A SharePoint metadata mapper for document type '{0}' is not implemented.", type.Name));
            }

            return mapper;
        }
    }
}
