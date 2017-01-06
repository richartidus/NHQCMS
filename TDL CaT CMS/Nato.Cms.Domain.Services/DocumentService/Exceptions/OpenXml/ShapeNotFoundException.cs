using System;
using System.Runtime.Serialization;
using DocumentFormat.OpenXml.Drawing;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions.OpenXml
{
    /// <summary>
    /// Exception thrown when a <see cref="Shape"/> cannot be found.
    /// </summary>
    [Serializable]
    internal class ShapeNotFoundException : OpenXmlElementNotFoundException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ShapeNotFoundException"/> class.
        /// </summary>
        protected ShapeNotFoundException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ShapeNotFoundException"/> class.
        /// </summary>
        /// <param name="message">Additional details about the exception.</param>
        protected ShapeNotFoundException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ShapeNotFoundException"/> class.
        /// </summary>
        /// <param name="message">Additional details about the exception.</param>
        /// <param name="inner">Exception that caused this exception.</param>
        protected ShapeNotFoundException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ShapeNotFoundException"/> class.
        /// </summary>
        /// <param name="info">Serialization info.</param>
        /// <param name="context">Streaming context.</param>
        protected ShapeNotFoundException(
            SerializationInfo info,
            StreamingContext context)
            : base(info, context)
        {
        }
    }
}
