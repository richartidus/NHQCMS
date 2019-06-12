using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Domain.Models.Exceptions
{
    /// <summary>
    /// Exception thrown when a document cannot be created.
    /// </summary>
    /// <remarks>
    /// This exception does not have any custom properties,
    /// thus it does not implement <see cref="ISerializable" />.
    /// </remarks>
    [Serializable]
    public sealed class CannotCreateDocumentException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CannotCreateDocumentException"/> class.
        /// </summary>
        public CannotCreateDocumentException()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CannotCreateDocumentException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        public CannotCreateDocumentException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CannotCreateDocumentException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="innerException">The inner exception.</param>
        public CannotCreateDocumentException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
