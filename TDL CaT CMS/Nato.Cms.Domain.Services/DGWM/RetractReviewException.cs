using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Domain.Services.DGWM
{
    /// <summary>
    /// Exception thrown when <see cref="DgwmWorkflowProcess.RetractReview"/> fails.
    /// </summary>
    [Serializable]
    public class RetractReviewException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RetractReviewException"/> class.
        /// </summary>
        public RetractReviewException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RetractReviewException"/> class.
        /// </summary>
        /// <param name="message">Details of the exception.</param>
        public RetractReviewException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RetractReviewException"/> class.
        /// </summary>
        /// <param name="message">Details of the exception.</param>
        /// <param name="inner">Exception causing this exception.</param>
        public RetractReviewException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RetractReviewException"/> class.
        /// </summary>
        /// <param name="info">Serialization info.</param>
        /// <param name="context">Streaming context.</param>
        protected RetractReviewException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
