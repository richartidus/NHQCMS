using System;
using System.Runtime.Serialization;
using DocumentFormat.OpenXml;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions.OpenXml
{
    /// <summary>
    /// Exception thrown when an <see cref="OpenXmlElement"/> cannot be found.
    /// </summary>
    [Serializable]
    public abstract class OpenXmlElementNotFoundException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OpenXmlElementNotFoundException"/> class.
        /// </summary>
        protected OpenXmlElementNotFoundException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenXmlElementNotFoundException"/> class.
        /// </summary>
        /// <param name="message">Additional details about the exception.</param>
        protected OpenXmlElementNotFoundException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenXmlElementNotFoundException"/> class.
        /// </summary>
        /// <param name="message">Additional details about the exception.</param>
        /// <param name="inner">Exception that caused this exception.</param>
        protected OpenXmlElementNotFoundException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenXmlElementNotFoundException"/> class.
        /// </summary>
        /// <param name="info">Serialization info.</param>
        /// <param name="context">Streaming context.</param>
        protected OpenXmlElementNotFoundException(
            SerializationInfo info,
            StreamingContext context)
            : base(info, context)
        {
        }
    }
}
