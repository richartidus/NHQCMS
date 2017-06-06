using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Domain.Models.Exceptions
{
    /// <summary>
    /// Thrown when the status of the revision cannot be changed
    /// </summary>
    [Serializable]
    public class CannotChangeRevisionStatusException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CannotChangeRevisionStatusException"/> class.
        /// </summary>
        public CannotChangeRevisionStatusException()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CannotChangeRevisionStatusException"/> class.
        /// </summary>
        /// <param name="message">Exception message</param>
        public CannotChangeRevisionStatusException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CannotChangeRevisionStatusException"/> class.
        /// </summary>
        /// <param name="message">Exception Message</param>
        /// <param name="inner">Inner exception that caused this exception</param>
        public CannotChangeRevisionStatusException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CannotChangeRevisionStatusException"/> class.
        /// </summary>
        /// <param name="info">Serialization information</param>
        /// <param name="context">Context to write to</param>
        protected CannotChangeRevisionStatusException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
