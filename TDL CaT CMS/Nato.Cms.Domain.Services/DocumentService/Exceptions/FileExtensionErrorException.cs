using System;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions
{
    /// <summary>
    /// Exception thrown when Path.GetExtension fails to get the file extension.
    /// </summary>
    public class FileExtensionErrorException : Exception
    {
        /// <summary>
        /// Thrown when Path.GetExtension fails to get the file extension.
        /// </summary>
        /// <param name="message">Error message for the exception.</param>
        public FileExtensionErrorException(string message)
            : base(message)
        {
        }
    }
}
