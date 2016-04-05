using System;

namespace Nato.Cms.Domain.Workflows.AccessRequests.Exceptions
{
    /// <summary>
    /// Exception thrown if there are no users to notify.
    /// </summary>
    public class NoNotificationUsersException : Exception
    {
        /// <summary>
        /// Exception thrown if there are no users to notify.
        /// </summary>
        public NoNotificationUsersException(string message)
            : base(message)
        {
        }
    }
}
