using System;
using System.Runtime.Serialization;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Exceptions
{
    /// <summary>
    /// Exception denoting that a <see cref="Group"/> does not have a previous <see cref="Meeting"/> with a status of
    /// <see cref="MeetingStatus.Closed"/>.
    /// </summary>
    [Serializable]
    public class NoClosedMeetingException : System.Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NoClosedMeetingException"/> class.
        /// </summary>
        public NoClosedMeetingException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NoClosedMeetingException"/> class.
        /// /// </summary>
        /// <param name="message">Message to construct the exception with.</param>
        public NoClosedMeetingException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NoClosedMeetingException"/> class.
        /// </summary>
        /// <param name="message">Message to construct the exception with.</param>
        /// <param name="inner">Inner exception to construct the exception with.</param>
        public NoClosedMeetingException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NoClosedMeetingException"/> class.
        /// </summary>
        /// <param name="info">Serialization information to construct the exception with.</param>
        /// <param name="context">Streaming context to construct the exception with.</param>
        protected NoClosedMeetingException(
          SerializationInfo info,
          StreamingContext context)
            : base(info, context)
        {
        }
    }
}
