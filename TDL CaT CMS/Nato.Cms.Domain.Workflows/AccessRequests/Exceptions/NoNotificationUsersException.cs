using System;

namespace Nato.Cms.Domain.Workflows.AccessRequests.Exceptions
{
    /// <summary>
    /// Exception thrown if there are no users to notify.
    /// </summary>
    public class NoNotificationUsersException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NoNotificationUsersException"/> class.
        /// </summary>
        /// <param name="message">Details of the exception message.</param>
        public NoNotificationUsersException(string message)
            : base(message)
        {
        }
    }
}
