namespace Nato.Cms.Domain.Services.UserService.Exceptions.PasswordValidation
{
    /// <summary>
    /// Exception thrown when a password does not meet minimum length requirements.
    /// </summary>
    public class PasswordMinimumLengthException : BasePasswordRequirementException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PasswordMinimumLengthException"/> class.
        /// </summary>
        /// <param name="minimumLength">Required minimum length that a password must meet.</param>
        public PasswordMinimumLengthException(int minimumLength)
            : base($"Password does not meet the minimum length of {minimumLength} characters.")
        {
            MinimumLength = minimumLength;
        }

        /// <summary>
        /// Gets the minimum length that a password must meet.
        /// </summary>
        public int MinimumLength { get; private set; }
    }
}
