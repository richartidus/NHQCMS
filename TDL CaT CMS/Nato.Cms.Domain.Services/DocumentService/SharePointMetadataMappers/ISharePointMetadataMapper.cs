using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers
{
    /// <summary>
    /// Interface that SharePoint metadata mappers must implement.
    /// </summary>
    interface ISharePointMetadataMapper
    {
        /// <summary>
        /// Updates the metadata associated with the file the mapper represents.
        /// </summary>
        /// <param name="revision">The CMS revision associated with the file.</param>
        void UpdateMetadata(Revision revision);
    }
}
