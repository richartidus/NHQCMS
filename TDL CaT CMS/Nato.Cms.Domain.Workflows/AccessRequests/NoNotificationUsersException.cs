using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Exception thrown if there are no users to notify.
    /// </summary>
    public class NoNotificationUsersException : Exception
    {
        /// <summary>
        /// Exception thrown if there are no users to notify.
        /// </summary>
        public NoNotificationUsersException(string message) : base(message) { }
    }
}
