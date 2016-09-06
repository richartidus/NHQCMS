using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions
{
    /// <summary>
    /// Exception thrown when a document is accessed by a <see cref="User"/> who does not meet the <see cref="Releasability"/> requirements.
    /// </summary>
    public class ReleasabilityException : BaseDocumentServiceException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityException"/> class.
        /// </summary>
        /// <param name="message">Error message for the exception.</param>
        public ReleasabilityException(string message)
            : base(message)
        {
        }
    }
}
