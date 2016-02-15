using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Exception thrown when an account is not the correct status for the action being performed.
    /// </summary>
    public class InvalidAccountStatusException : Exception
    {
        /// <summary>
        /// Exception thrown when an account is not the correct status for the action being performed.
        /// </summary>
        public InvalidAccountStatusException(string message) : base(message) { }
    }
}
