using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.CapabilityTeamDocumentMappers
{
    /// <summary>
    /// Maps metadata between Working Paper document revisions and the stored file within SharePoint.
    /// </summary>
    class WorkingPaperMetadataMapper : BaseCapabilityTeamDocumentMetadataMapper<WorkingPaperContentType>
    {
        /// <summary>
        /// Creates a mapper for the passed SharePoint file.
        /// </summary>
        /// <param name="sharePointFile">The SharePoint file to update the metadata of.</param>
        public WorkingPaperMetadataMapper(File sharePointFile)
            : base(new WorkingPaperContentType(sharePointFile)) { }

        /// <summary>
        /// Updates metadata that is not included in the base mapper.
        /// </summary>
        /// <param name="revision">The CMS revision object to get data from.</param>
        protected override void UpdateAdditionalMetadata(Revision revision)
        {
            //Working papers have no additional metadata, do nothing here.
        }
    }
}
