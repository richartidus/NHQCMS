using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.CapabilityTeamDocumentMappers
{
    /// <summary>
    /// Maps metadata between a generic Paper document revision and the stored file within SharePoint.
    /// </summary>
    class PaperMetadataMapper<T> : BaseCapabilityTeamDocumentMetadataMapper<T> where T : DocumentRevisionContentType
    {
        /// <summary>
        /// Creates a mapper for the passed SharePoint file.
        /// </summary>
        /// <param name="contentType">The content type update the metadata of.</param>
        public PaperMetadataMapper(T contentType)
            : base(contentType) { }

        /// <summary>
        /// Updates metadata that is not included in the base mapper.
        /// </summary>
        /// <param name="revision">The CMS revision object to get data from.</param>
        protected override void UpdateAdditionalMetadata(Revision revision)
        {
            //Papers have no additional metadata, do nothing here.
        }
    }
}
