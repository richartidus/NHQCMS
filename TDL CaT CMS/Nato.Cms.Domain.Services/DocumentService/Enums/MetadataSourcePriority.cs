namespace Nato.Cms.Domain.Services.DocumentService.Enums
{
    /// <summary>
    /// The source that should take priority when updating metadata.
    /// </summary>
    public enum MetadataSourcePriority
    {
        /// <summary>
        /// Always use the metadata property stored within the CMS data store.
        /// </summary>
        AlwaysCmsDataStoreProperty, 

        /// <summary>
        /// Use the metadata property in the CMS data store if it exists, otherwise use the document property.
        /// </summary>
        PrioritiseCmsDataStoreProperty, 

        /// <summary>
        /// Use the metadata property in the document if it exists, otherwise use the CMS data store property.
        /// </summary>
        PrioritiseDocumentProperty
    }
}
