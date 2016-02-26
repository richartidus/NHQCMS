using System;

namespace Nato.Cms.SharePointIntegration.Exceptions
{
    /// <summary>
    /// Thrown when an unsupported file type is passed to a function.
    /// </summary>
    public class UnsupportedFileTypeException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UnsupportedFileTypeException"/> class.
        /// </summary>
        /// <param name="message">Description of why exception was thrown.</param>
        public UnsupportedFileTypeException(string message)
            : base(message)
        {
        }
    }
}
