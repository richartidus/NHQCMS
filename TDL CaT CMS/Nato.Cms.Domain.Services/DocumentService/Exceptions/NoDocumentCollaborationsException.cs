using System;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions
{
    /// <summary>
    /// Exception thrown when a Get call to the repository for <see cref="DocumentCollaboration"/> list is empty.
    /// </summary>
    public class NoDocumentCollaborationsException : Exception
    {
        /// <summary>
        /// Thrown when a list of <see cref="DocumentCollaboration"/> is empty.
        /// </summary>
        /// <param name="message">Error message for the exception.</param>
        public NoDocumentCollaborationsException(string message) : base(message)
        {
                
        }
    }
}
