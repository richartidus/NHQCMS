using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Exceptions
{
    /// <summary>
    /// Exception for signifying that a Calendar Event could not be found.
    /// </summary>
    [Serializable]
    public class CalendarEventNotFoundException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarEventNotFoundException"/> class.
        /// </summary>
        public CalendarEventNotFoundException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarEventNotFoundException"/> class.
        /// </summary>
        /// <param name="message">Message for the exception.</param>
        public CalendarEventNotFoundException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarEventNotFoundException"/> class.
        /// </summary>
        /// <param name="message">Message for the exception.</param>
        /// <param name="inner">The inner exception.</param>
        public CalendarEventNotFoundException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarEventNotFoundException"/> class.
        /// </summary>
        /// <param name="info">The serialization information for the exception.</param>
        /// <param name="context">The Steaming context for the exception.</param>
        protected CalendarEventNotFoundException(
          SerializationInfo info,
          StreamingContext context)
            : base(info, context)
        {
        }
    }
}
