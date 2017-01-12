using System;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync
{
    /// <summary>
    /// Exception thrown when metadata sync fails.
    /// </summary>
    public class MetadataSyncException : Exception
    {
        /// <summary>
        /// Exception thrown when metadata sync fails.
        /// </summary>
        /// <param name="innerException">Exception containing reason sync failed.</param>
        public MetadataSyncException(Exception innerException)
            : base(innerException.Message, innerException)
        {
        }
    }
}
