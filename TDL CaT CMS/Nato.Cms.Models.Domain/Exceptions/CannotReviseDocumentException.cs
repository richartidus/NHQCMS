using System;

namespace Nato.Cms.Models.Domain.Exceptions
{
    /// <summary>
    /// Exception thrown when a document cannot be revised
    /// </summary>
    /// <remarks>
    /// This exception does not have any custom properties, 
    /// thus it does not implement ISerializable.
    /// </remarks>
    [Serializable]
    public sealed class CannotReviseDocumentException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CannotReviseDocumentExceptionException"/> class.
        /// </summary>
        public CannotReviseDocumentException()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CannotReviseDocumentExceptionException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        public CannotReviseDocumentException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CannotReviseDocumentExceptionException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="innerException">The inner exception.</param>
        public CannotReviseDocumentException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
