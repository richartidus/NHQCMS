using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Exceptions
{
    /// <summary>
    /// Exception representing an invalid request to join a <see cref="Group"/>.
    /// </summary>
    [Serializable]
    public class InvalidGroupJoinRequestException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidGroupJoinRequestException"/> class.
        /// </summary>
        public InvalidGroupJoinRequestException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidGroupJoinRequestException"/> class.
        /// </summary>
        /// <param name="message">Message regarding the exception being thrown.</param>
        public InvalidGroupJoinRequestException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidGroupJoinRequestException"/> class.
        /// </summary>
        /// <param name="message">Message regarding the exception being thrown.</param>
        /// <param name="inner">Inner exception being thrown.</param>
        public InvalidGroupJoinRequestException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidGroupJoinRequestException"/> class.
        /// </summary>
        /// <param name="info">The serialization information for the exception.</param>
        /// <param name="context">The streaming context for the exception.</param>
        protected InvalidGroupJoinRequestException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
        }
    }
}