using System;
using System.Text.RegularExpressions;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.Exceptions.PasswordValidation;

namespace Nato.Cms.Domain.Services.UserService
{
    /// <summary>
    /// Service for validating passwords.
    /// </summary>
    public class PasswordValidationService
    {
        /// <summary>
        /// Service that passwords will be used with.
        /// </summary>
        private readonly IMembershipService _membershipService;

        /// <summary>
        /// Initializes a new instance of the <see cref="PasswordValidationService"/> class.
        /// </summary>
        /// <param name="membershipService">Service that passwords will be used with.</param>
        public PasswordValidationService(IMembershipService membershipService)
        {
            if (membershipService == null)
            {
                throw new ArgumentNullException(nameof(membershipService));
            }

            _membershipService = membershipService;
        }

        /// <summary>
        /// Gets <see cref="Regex"/> for matching non-alphanumeric characters.
        /// </summary>
        public static Regex NonAlphanumericRegex => new Regex("[^A-Za-z0-9]");

        /// <summary>
        /// Validates a password to ensure it matches security requirements.
        /// </summary>
        /// <param name="password">Password to validate.</param>
        public void ValidatePassword(string password)
        {
            var minimumPasswordLength = _membershipService.GetMinimumPasswordLength();
            if (password.Length < minimumPasswordLength)
            {
                throw new PasswordMinimumLengthException(minimumPasswordLength);
            }

            var minimumNonAlphanumericCharacters = _membershipService.GetMinimumPasswordNonAlphaNumericCharacters();
            if (NonAlphanumericRegex.Matches(password).Count < minimumNonAlphanumericCharacters)
            {
                throw new PasswordMinimumNonAlphaNumericException(minimumNonAlphanumericCharacters);
            }

            var strengthRegex = _membershipService.GetPasswordStrengthRegex();
            if (strengthRegex.IsMatch(password) == false)
            {
                throw new PasswordRegexStrengthException(strengthRegex);
            }
        }
    }
}
