using System;

namespace Nato.Cms.Domain.Workflows.AccessRequests.Exceptions
{
    /// <summary>
    /// Exception thrown when a user type is invalid on an access request.
    /// </summary>
    [Serializable]
    public class InvalidRoleException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidRoleException"/> class.
        /// </summary>
        public InvalidRoleException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidRoleException"/> class.
        /// </summary>
        /// <param name="message">Details of the exception message.</param>
        public InvalidRoleException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidRoleException"/> class.
        /// </summary>
        /// <param name="message">Details of the exception message.</param>
        /// <param name="inner">Exception causing this exception.</param>
        public InvalidRoleException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
