using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Domain.Models.Exceptions
{
    /// <summary>
    /// Thrown when the proposed hierarchy change would result in a cyclic hierarchy
    /// </summary>
    [Serializable]
    public class CyclicHeirarchyException : ApplicationException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CyclicHeirarchyException"/> class.
        /// </summary>
        public CyclicHeirarchyException()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CyclicHeirarchyException"/> class.
        /// </summary>
        /// <param name="message">Exception message</param>
        public CyclicHeirarchyException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CyclicHeirarchyException"/> class.
        /// </summary>
        /// <param name="message">Exception Message</param>
        /// <param name="inner">Inner exception that caused this exception</param>
        public CyclicHeirarchyException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CyclicHeirarchyException"/> class.
        /// </summary>
        /// <param name="info">Serialization information</param>
        /// <param name="context">Context to write to</param>
        protected CyclicHeirarchyException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
