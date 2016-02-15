using System;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions
{
    /// <summary>
    /// Exception thrown when an attempt to check in an unknown file type is attempted.
    /// </summary>
    public class InvalidFileTypeException : Exception
    {
        /// <summary>
        /// Thrown when an attempt to check in an unknown file type is attempted.
        /// </summary>
        /// <param name="message">Error message for the exception.</param>
        public InvalidFileTypeException(string message)
            : base(message)
        {
        }
    }
}
