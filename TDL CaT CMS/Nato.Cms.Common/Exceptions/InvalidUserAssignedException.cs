using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Common.Exceptions
{
    /// <summary>
    /// Custom exception for when the new user to assign fails validation or do not meet the criteria to be assigned.
    /// </summary>
    public class InvalidUserAssignedException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidUserAssignedException"/> class.
        /// </summary>
        public InvalidUserAssignedException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidUserAssignedException"/> class.
        /// </summary>
        /// <param name="message">The message to create the exception with.</param>
        /// <param name="paramName">Name of the parameter that caused the exception.</param>
        public InvalidUserAssignedException(string message, string paramName)
            : base($"{message} | Parameter: {paramName}")
        {
            ParamName = paramName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidUserAssignedException"/> class.
        /// </summary>
        /// <param name="message">The message to create the exception with.</param>
        /// <param name="innerException">Any inner exception to keep the stack trace.</param>
        public InvalidUserAssignedException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidUserAssignedException"/> class.
        /// </summary>
        /// <param name="info">Serialization information.</param>
        /// <param name="context">Streaming context.</param>
        public InvalidUserAssignedException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// Gets the parameter that caused the exception.
        /// </summary>
        public string ParamName { get; private set; }
    }
}
