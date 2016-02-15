using System;

namespace Nato.Cms.Domain.Workflows.Documents.Exceptions
{
    /// <summary>
    /// Exception thrown when no draft document exists.
    /// </summary>
    internal class NoDraftDocumentException : Exception
    {
        /// <summary>
        /// Exception thrown when no draft document exists.
        /// </summary>
        public NoDraftDocumentException(string message)
            : base(message)
        {
        }
    }
}
