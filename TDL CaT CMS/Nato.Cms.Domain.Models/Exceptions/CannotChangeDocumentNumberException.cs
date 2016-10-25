using System;

namespace Nato.Cms.Domain.Models.Exceptions
{
    /// <summary>
    /// Exception for a <see cref="Document"/> not being in a state to have its <see cref="Document.DocumentNumber"/>
    /// modified.
    /// </summary>
    [Serializable]
    public class CannotChangeDocumentNumberException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CannotChangeDocumentNumberException"/> class.
        /// </summary>
        public CannotChangeDocumentNumberException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CannotChangeDocumentNumberException"/> class.
        /// </summary>
        /// <param name="message">The message for the exception.</param>
        public CannotChangeDocumentNumberException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CannotChangeDocumentNumberException"/> class.
        /// </summary>
        /// <param name="message">Message for the exception.</param>
        /// <param name="inner">The inner exception for the exception.</param>
        public CannotChangeDocumentNumberException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CannotChangeDocumentNumberException"/> class.
        /// </summary>
        /// <param name="info">The serialization information for the exception.</param>
        /// <param name="context">The context for the exception.</param>
        protected CannotChangeDocumentNumberException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
        }
    }
}
