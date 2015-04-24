using System;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions
{
    /// <summary>
    /// Exception thrown when a content type is consistent within the same document.
    /// </summary>
    public class InconsistentContentTypeException : Exception
    {
        /// <summary>
        /// Thrown when a content type is consistent within the same document.
        /// </summary>
        /// <param name="message">Error message for the exception.</param>
        public InconsistentContentTypeException(string message) : base(message) { }
    }
}
