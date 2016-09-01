namespace Nato.Cms.Domain.Services.UserService.Exceptions.PasswordValidation
{
    /// <summary>
    /// Exception thrown when a password does not contain the minimum number of non-alphanumeric characters.
    /// </summary>
    public class PasswordMinimumNonAlphaNumericException : BasePasswordRequirementException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PasswordMinimumNonAlphaNumericException"/> class.
        /// </summary>
        /// <param name="minimumNonAlphaCharacters">
        /// Minimum number of non-alphanumeric characters that a password must contain.
        /// </param>
        public PasswordMinimumNonAlphaNumericException(int minimumNonAlphaCharacters)
            : base($"Password does not contain at least {minimumNonAlphaCharacters} non-alphanumeric characters.")
        {
            MinimumNonAlphaCharacters = minimumNonAlphaCharacters;
        }

        /// <summary>
        /// Gets the minimum number of non-alphanumeric characters that a password must contain.
        /// </summary>
        public int MinimumNonAlphaCharacters { get; private set; }
    }
}
