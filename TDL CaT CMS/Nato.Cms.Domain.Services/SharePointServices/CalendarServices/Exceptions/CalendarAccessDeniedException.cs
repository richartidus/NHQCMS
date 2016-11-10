using System;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Exceptions
{
    /// <summary>
    /// Exception for when an authorised access request has been made for a calendar.
    /// </summary>
    [Serializable]
    public class CalendarAccessDeniedException : BasePermissionException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarAccessDeniedException"/> class.
        /// </summary>
        /// <param name="message">The message of the exception.</param>
        public CalendarAccessDeniedException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarAccessDeniedException"/> class.
        /// </summary>
        /// <param name="info">Serialization information for the exception.</param>
        /// <param name="context">The streaming context for the exception.</param>
        protected CalendarAccessDeniedException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
        }
    }
}
