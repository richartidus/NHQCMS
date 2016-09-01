using System;

namespace Nato.Cms.Domain.Services.UserService.Exceptions.PasswordValidation
{
    /// <summary>
    /// Exception thrown when a password does not meet password requirements.
    /// </summary>
    public class PasswordRequirementException : Exception
    {
        /// <summary>
        /// Exception thrown when a password does not meet password requirements.
        /// </summary>
        public PasswordRequirementException(string message)
            : base(message)
        {
        }
    }
}
