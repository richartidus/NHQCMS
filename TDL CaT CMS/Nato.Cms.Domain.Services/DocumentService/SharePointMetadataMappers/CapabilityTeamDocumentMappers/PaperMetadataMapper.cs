using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.CapabilityTeamDocumentMappers
{
    /// <summary>
    /// Maps metadata between a generic Paper document revision and the stored file within SharePoint.
    /// </summary>
    internal class PaperMetadataMapper<T> : BaseCapabilityTeamDocumentMetadataMapper<T>
        where T : DocumentRevisionContentType
    {
        /// <summary>
        /// Creates a mapper for the passed SharePoint file.
        /// </summary>
        /// <param name="revision">The CMS revision object to get data from.</param>
        /// <param name="contentType">The content type update the metadata of.</param>
        public PaperMetadataMapper(Revision revision, T contentType)
            : base(revision, contentType)
        {
        }

        /// <summary>
        /// Updates metadata that is not included in the base mapper.
        /// </summary>
        protected override void UpdateAdditionalMetadata()
        {
            // Papers have no additional metadata, do nothing here.
        }
    }
}
