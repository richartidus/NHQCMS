using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Domain.Models.Exceptions
{
    /// <summary>
    /// Exception thrown when perofrming an invalid operation on a review workflow.
    /// </summary>
    public class InvalidWorkflowOperationException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidWorkflowOperationException"/> class.
        /// /// </summary>
        public InvalidWorkflowOperationException() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidWorkflowOperationException"/> class.
        /// /// </summary>
        /// <param name="message">Message to construct the exception with.</param>
        public InvalidWorkflowOperationException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidWorkflowOperationException"/> class.
        /// </summary>
        /// <param name="message">Message to construct the exception with.</param>
        /// <param name="inner">Inner exception to construct the exception with.</param>
        public InvalidWorkflowOperationException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidWorkflowOperationException"/> class.
        /// </summary>
        /// <param name="info">Serialization information to construct the exception with.</param>
        /// <param name="context">Streaming context to construct the exception with.</param>
        protected InvalidWorkflowOperationException(
          SerializationInfo info,
          StreamingContext context)
            : base(info, context)
        {
        }
    }
}
