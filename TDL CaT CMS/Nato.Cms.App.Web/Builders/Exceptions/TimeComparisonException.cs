using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Nato.Cms.App.Web.Builders.Exceptions
{
    /// <summary>
    /// Custom exception for when a date/time comparison is flagged as incorrect.
    /// </summary>
    [Serializable]
    public class TimeComparisonException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TimeComparisonException"/> class.
        /// </summary>
        public TimeComparisonException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TimeComparisonException"/> class.
        /// </summary>
        /// <param name="message">The message to create the exception with.</param>
        public TimeComparisonException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TimeComparisonException"/> class.
        /// </summary>
        /// <param name="message">The message to create the exception with.</param>
        /// <param name="paramName">Name of the parameter that caused the exception.</param>
        public TimeComparisonException(string message, string paramName)
            : base($"{message} | Parameter : {paramName}")
        {
            ParamName = paramName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TimeComparisonException"/> class.
        /// </summary>
        /// <param name="message">The message to create the exception with.</param>
        /// <param name="inner">Any inner exception to keep the stack trace.</param>
        public TimeComparisonException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TimeComparisonException"/> class.
        /// </summary>
        /// <param name="info">Serialization information.</param>
        /// <param name="context">Streaming context.</param>
        protected TimeComparisonException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// Gets the name of the parameter that caused the exception.
        /// </summary>
        public string ParamName { get; private set; }
    }
}