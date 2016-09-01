using System;

namespace Nato.Cms.Domain.Services.UserService.Exceptions.PasswordValidation
{
    /// <summary>
    /// Exception thrown when a password does not meet password requirements.
    /// </summary>
    public abstract class BasePasswordRequirementException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BasePasswordRequirementException"/> class.
        /// </summary>
        /// <param name="message">Description of what caused the exception.</param>
        protected BasePasswordRequirementException(string message)
            : base(message)
        {
        }
    }
}
