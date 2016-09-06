using System.Text.RegularExpressions;

namespace Nato.Cms.Domain.Services.UserService.Exceptions.PasswordValidation
{
    /// <summary>
    /// Exception thrown when a password does not match the strength regular expression.
    /// </summary>
    public class PasswordRegexStrengthException : BasePasswordRequirementException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PasswordRegexStrengthException"/> class.
        /// </summary>
        /// <param name="strengthRegex">Regex that passwords must meet.</param>
        public PasswordRegexStrengthException(Regex strengthRegex)
            : base("Password does not meet strength requirements.")
        {
            StrengthRegex = strengthRegex;
        }

        /// <summary>
        /// Gets the <see cref="Regex"/> that a password must match.
        /// </summary>
        public Regex StrengthRegex { get; private set; }
    }
}
