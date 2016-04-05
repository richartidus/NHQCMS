using System;

namespace Nato.Cms.Domain.Workflows.AccessRequests.Exceptions
{
    /// <summary>
    /// Exception thrown on validation failures in an <see cref="IAccessRequest"/>.
    /// </summary>
    [Serializable]
    public abstract class AccessRequestValidationException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestValidationException"/> class.
        /// </summary>
        protected AccessRequestValidationException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestValidationException"/> class.
        /// </summary>
        /// <param name="message">Description of failed validation.</param>
        protected AccessRequestValidationException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestValidationException"/> class.
        /// </summary>
        /// <param name="message">Description of failed validation.</param>
        /// <param name="inner">Exception causing this exception.</param>
        protected AccessRequestValidationException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
