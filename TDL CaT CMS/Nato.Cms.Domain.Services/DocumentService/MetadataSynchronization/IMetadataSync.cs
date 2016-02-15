namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization
{
    /// <summary>
    /// Interface that MetadataSync classes must implement.
    /// </summary>
    internal interface IMetadataSync
    {
        /// <summary>
        /// Updates metadata between the classes objects.
        /// </summary>
        void Sync();
    }
}
