using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Domain.Services.EntityServices.Exceptions
{
    /// <summary>
    /// Exception to throw when an attempt is made to close a Comment Period / Silence Procedure that has either; already been closed, or if the document never had one.
    /// </summary>
    [Serializable]
    public class InvalidDocumentStateException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidDocumentStateException"/> class.
        /// </summary>
        public InvalidDocumentStateException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidDocumentStateException"/> class.
        /// </summary>
        /// <param name="message">Additional details about the exception.</param>
        public InvalidDocumentStateException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidDocumentStateException"/> class.
        /// </summary>
        /// <param name="message">Additional details about the exception.</param>
        /// <param name="inner">Exception that caused this exception.</param>
        public InvalidDocumentStateException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidDocumentStateException"/> class.
        /// </summary>
        /// <param name="info">Serialization info.</param>
        /// <param name="context">Streaming context.</param>
        protected InvalidDocumentStateException(
          SerializationInfo info,
          StreamingContext context)
            : base(info, context)
        {
        }
    }
}
