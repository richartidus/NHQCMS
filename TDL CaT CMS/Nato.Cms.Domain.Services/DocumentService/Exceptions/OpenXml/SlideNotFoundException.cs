using System;
using System.Runtime.Serialization;
using DocumentFormat.OpenXml.Presentation;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions.OpenXml
{
    /// <summary>
    /// Exception thrown when a <see cref="Slide"/> cannot be found.
    /// </summary>
    [Serializable]
    internal class SlideNotFoundException : BaseOpenXmlElementNotFoundException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SlideNotFoundException"/> class.
        /// </summary>
        public SlideNotFoundException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SlideNotFoundException"/> class.
        /// </summary>
        /// <param name="message">Additional details about the exception.</param>
        public SlideNotFoundException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SlideNotFoundException"/> class.
        /// </summary>
        /// <param name="message">Additional details about the exception.</param>
        /// <param name="inner">Exception that caused this exception.</param>
        public SlideNotFoundException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SlideNotFoundException"/> class.
        /// </summary>
        /// <param name="info">Serialization info.</param>
        /// <param name="context">Streaming context.</param>
        protected SlideNotFoundException(
            SerializationInfo info,
            StreamingContext context)
            : base(info, context)
        {
        }
    }
}
