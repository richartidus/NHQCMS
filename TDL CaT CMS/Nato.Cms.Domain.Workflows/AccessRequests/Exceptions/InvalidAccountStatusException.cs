using System;

namespace Nato.Cms.Domain.Workflows.AccessRequests.Exceptions
{
    /// <summary>
    /// Exception thrown when an account is not the correct status for the action being performed.
    /// </summary>
    public class InvalidAccountStatusException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidAccountStatusException"/> class.
        /// </summary>
        /// <param name="message">Details of the exception message.</param>
        public InvalidAccountStatusException(string message)
            : base(message)
        {
        }
    }
}
