using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Models.Domain.Exceptions
{
    /// <summary>
    /// Thrown when the status of the revision cannot be changed
    /// </summary>
    [Serializable]
    public class CannotChangeRevisionStatusException : Exception
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        public CannotChangeRevisionStatusException()
            : base()
        {

        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="message">Exception message</param>
        public CannotChangeRevisionStatusException(string message)
            : base(message)
        {

        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="message">Exception Message</param>
        /// <param name="inner">Inner exception that caused this exception</param>
        public CannotChangeRevisionStatusException(string message, Exception inner)
            : base(message, inner)
        {

        }

        /// <summary>
        /// Serialization constructor
        /// </summary>
        /// <param name="info">Serialization information</param>
        /// <param name="context">Context to write to</param>
        protected CannotChangeRevisionStatusException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {

        }
    }
}
