using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Domain.Services.UserService.Exceptions
{
    /// <summary>
    /// Thrown when an Administrator tries to qualify a user with Super User status when they do not meet the requirements.
    /// </summary>
    public class InvalidSuperUserException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidSuperUserException"/> class.
        /// </summary>
        public InvalidSuperUserException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidSuperUserException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        public InvalidSuperUserException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidSuperUserException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        /// <param name="innerException">The inner exception.</param>
        public InvalidSuperUserException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidSuperUserException"/> class.
        /// </summary>
        /// <param name="info">Serialization information.</param>
        /// <param name="context">Streaming context.</param>
        public InvalidSuperUserException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
