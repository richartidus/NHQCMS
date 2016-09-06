using System;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions
{
    /// <summary>
    /// Base exception for <see cref="DocumentService"/> functionality.
    /// </summary>
    public abstract class BaseDocumentServiceException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDocumentServiceException"/> class.
        /// </summary>
        /// <param name="message">Error message for the exception.</param>
        public BaseDocumentServiceException(string message)
            : base(message)
        {
        }
    }
}
