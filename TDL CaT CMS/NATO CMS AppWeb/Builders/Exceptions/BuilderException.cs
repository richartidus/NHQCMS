using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Nato.Cms.App.Web.Builders.Exceptions
{
    /// <summary>
    /// Custom exception for builders to throw when calling Build.
    /// </summary>
    public class BuilderException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BuilderException"/> class.
        /// </summary>
        public BuilderException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuilderException"/> class.
        /// </summary>
        /// <param name="message">The message to create the exception with.</param>
        /// <param name="paramName">Name of the parameter that caused the Exception.</param>
        public BuilderException(string message, string paramName)
            : base($"{message}, {paramName}")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuilderException"/> class.
        /// </summary>
        /// <param name="message">The message to create the exception with.</param>
        /// <param name="innerException">Any inner exception to keep the stack trace.</param>
        public BuilderException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuilderException"/> class.
        /// </summary>
        /// <param name="info">Serialization information.</param>
        /// <param name="context">Streaming context.</param>
        protected BuilderException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}