using System;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions
{
    /// <summary>
    /// Exception thrown when a published revisions cannot be found as a PDF file.
    /// </summary>
    public class PublishedPdfNotFoundException : Exception
    {
        /// <summary>
        /// Thrown when a published revisions cannot be found as a PDF file.
        /// </summary>
        /// <param name="message">Further exception details.</param>
        public PublishedPdfNotFoundException(string message)
            : base(message)
        {
        }
    }
}
