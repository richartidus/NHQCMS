using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Domain.Repositories.Exceptions
{
    /// <summary>
    /// Exception thrown when an entity already exists within the data source.
    /// </summary>
    [Serializable]
    public class EntityExistsException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EntityExistsException"/> class.
        /// </summary>
        public EntityExistsException() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="EntityExistsException"/> class.
        /// </summary>
        /// <param name="message">Message of the exception.</param>
        public EntityExistsException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EntityExistsException"/> class.
        /// </summary>
        /// <param name="message">Message of the exception.</param>
        /// <param name="innerException">The inner exception for the exception.</param>
        public EntityExistsException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EntityExistsException"/> class.
        /// </summary>
        /// <param name="info">Serialization information for the exception.</param>
        /// <param name="context">Streaming context for the exception.</param>
        protected EntityExistsException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
