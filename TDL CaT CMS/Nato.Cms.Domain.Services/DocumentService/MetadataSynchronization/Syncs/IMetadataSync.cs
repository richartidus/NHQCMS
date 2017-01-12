namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Sync
{
    /// <summary>
    /// Interface that MetadataSync classes must implement.
    /// </summary>
    public interface IMetadataSync
    {
        /// <summary>
        /// Updates metadata between the classes objects.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        void Sync(bool prioritizeCms = false);
    }
}
