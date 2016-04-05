namespace Nato.Cms.Domain.Workflows.AccessRequests.Exceptions
{
    /// <summary>
    /// Exception thrown when a user type is invalid on an access request.
    /// </summary>
    public class InvalidRoleException : AccessRequestValidationException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidRoleException"/> class.
        /// </summary>
        /// <param name="message">Description of why the exception was thrown.</param>
        public InvalidRoleException(string message)
            : base(message)
        {
        }
    }
}
