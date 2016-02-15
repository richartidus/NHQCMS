using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Models.Domain.Exceptions
{
    /// <summary>
    /// Exception thrown if there is no current meeting.
    /// </summary>
    [Serializable]
    public class NoCurrentMeetingException : Exception
    {
        public NoCurrentMeetingException()
        {
        }

        public NoCurrentMeetingException(string message)
            : base(message)
        {
        }

        public NoCurrentMeetingException(string message, Exception inner)
            : base(message, inner)
        {
        }

        protected NoCurrentMeetingException(
            SerializationInfo info, 
            StreamingContext context)
            : base(info, context)
        {
        }
    }
}
