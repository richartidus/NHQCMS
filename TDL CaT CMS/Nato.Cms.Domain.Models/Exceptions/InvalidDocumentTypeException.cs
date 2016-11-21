using System;

namespace Nato.Cms.Domain.Models.Exceptions
{
    /// <summary>
    /// Indicates that an invalid <see cref="DocumentType"/> has been referenced.
    /// </summary>
    [Serializable]
    public class InvalidDocumentTypeException : System.Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidDocumentTypeException"/> class.
        /// /// </summary>
        public InvalidDocumentTypeException() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidDocumentTypeException"/> class.
        /// /// </summary>
        /// <param name="message">Message to construct the exception with.</param>
        public InvalidDocumentTypeException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidDocumentTypeException"/> class.
        /// </summary>
        /// <param name="message">Message to construct the exception with.</param>
        /// <param name="inner">Inner exception to construct the exception with.</param>
        public InvalidDocumentTypeException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidDocumentTypeException"/> class.
        /// </summary>
        /// <param name="info">Serialization information to construct the exception with.</param>
        /// <param name="context">Streaming context to construct the exception with.</param>
        protected InvalidDocumentTypeException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
        }
    }
}
