using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Domain.Models.Exceptions
{
    /// <summary>
    /// Exception thrown if the current meeting cannot be closed.
    /// </summary>
    [Serializable]
    public class CannotCloseMeetingException : Exception
    {
        public CannotCloseMeetingException()
        {
        }

        public CannotCloseMeetingException(string message)
            : base(message)
        {
        }

        public CannotCloseMeetingException(string message, Exception inner)
            : base(message, inner)
        {
        }

        protected CannotCloseMeetingException(
            SerializationInfo info,
            StreamingContext context)
            : base(info, context)
        {
        }
    }
}
