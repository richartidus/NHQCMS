using System;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions
{
    /// <summary>
    /// Exception thrown when a revision does not exist.
    /// </summary>
    public class RevisionNotFoundException : Exception
    {
        /// <summary>
        /// Thrown when a revision does not exist.
        /// </summary>
        /// <param name="message">Error message for the exception.</param>
        public RevisionNotFoundException(string message)
            : base(message)
        {
        }
    }
}
