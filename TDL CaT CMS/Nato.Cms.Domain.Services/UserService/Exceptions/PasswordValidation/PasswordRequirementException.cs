using System;

namespace Nato.Cms.Domain.Services.UserService.Exceptions.PasswordValidation
{
    /// <summary>
    /// Exception thrown when a password does not meet password requirements.
    /// </summary>
    public class PasswordRequirementException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PasswordRequirementException"/> class.
        /// </summary>
        /// <param name="message">Description of what caused the exception.</param>
        public PasswordRequirementException(string message)
            : base(message)
        {
        }
    }
}
