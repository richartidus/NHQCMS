using System;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions
{
    /// <summary>
    /// Exception thrown when a revision does not contain a File when one is required.
    /// </summary>
    public class RevisionFileNotFoundException : Exception
    {
        /// <summary>
        /// Thrown when a revision does not contain a File when one is required.
        /// </summary>
        /// <param name="message">Error message for the exception.</param>
        public RevisionFileNotFoundException(string message)
            : base(message)
        {
        }
    }
}
