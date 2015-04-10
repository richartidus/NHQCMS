using System;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions
{
    /// <summary>
    /// Exception thrown when a draft operation is performed on a non-draft revision.
    /// </summary>
    public class NotDraftRevisionException : Exception
    {
        /// <summary>
        /// Thrown when a draft operation is performed on a non-draft revision.
        /// </summary>
        /// <param name="message">Error message for the exception.</param>
        public NotDraftRevisionException(string message) : base(message) { }
    }
}
