using System;

namespace Nato.Cms.SharePointIntegration.Exceptions
{
    public class UnsupportedFileTypeException : Exception
    {
        /// <summary>
        /// Thrown when an unsupported file type is passed to a function.
        /// </summary>
        public UnsupportedFileTypeException(string message) : base(message) { }
    }
}
