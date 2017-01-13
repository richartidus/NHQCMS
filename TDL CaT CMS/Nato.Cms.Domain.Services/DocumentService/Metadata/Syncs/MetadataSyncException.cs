using System;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs
{
    /// <summary>
    /// Exception thrown when metadata sync fails.
    /// </summary>
    public class MetadataSyncException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataSyncException"/> class.
        /// </summary>
        /// <param name="innerException">Exception containing reason sync failed.</param>
        public MetadataSyncException(Exception innerException)
            : base(innerException.Message, innerException)
        {
        }
    }
}
