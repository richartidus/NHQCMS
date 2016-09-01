using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.Exceptions.PasswordValidation;

namespace Nato.Cms.Domain.Services.Tests.UserService
{
    /// <summary>
    /// Unit tests for <see cref="PasswordValidationService"/>.
    /// </summary>
    [TestClass]
    public class PasswordValidationServiceTests
    {
        /// <summary>
        /// Minimum password length to use in tests.
        /// </summary>
        private const int MinimumPasswordLength = 7;

        /// <summary>
        /// Minimum number of non-alphanumeric characters to use in tests.
        /// </summary>
        private const int MinimumNonAlphaNumericCharacters = 1;

        /// <summary>
        /// Password considered valid in tests.
        /// </summary>
        private const string ValidPassword = "Val1dPassw0rd!";

        /// <summary>
        /// Ensures that the constructor of <see cref="PasswordValidationService"/> throws if a null
        /// <see cref="IMembershipService"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullMembershipService_Throws()
        {
            try
            {
                // Act.
                new PasswordValidationService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                // Assert.
                Assert.AreEqual("membershipService", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="PasswordValidationService.ValidatePassword"/> does not throw if a valid password is
        /// provided.
        /// </summary>
        [TestMethod]
        public void ValidatePassword_Valid_NoException()
        {
            // Arrange.
            var passwordValidationService = GetPasswordValidationService();

            try
            {
                // Act.
                passwordValidationService.ValidatePassword(ValidPassword);
            }
            catch (Exception exception)
            {
                // Assert.
                Assert.Fail($"{exception.GetType()} was thrown.");
            }
        }

        /// <summary>
        /// Ensures <see cref="PasswordValidationService.ValidatePassword"/> throws a
        /// <see cref="PasswordMinimumLengthException"/> when the provided password is too short.
        /// </summary>
        [TestMethod]
        public void ValidatePassword_TooShort_Throws()
        {
            // Arrange.
            var shortPassword = ValidPassword.Substring(0, MinimumPasswordLength - 1);
            var passwordValidationService = GetPasswordValidationService();

            try
            {
                // Act.
                passwordValidationService.ValidatePassword(shortPassword);
                Assert.Fail($"{nameof(PasswordMinimumLengthException)} not thrown.");
            }
            catch (PasswordMinimumLengthException exception)
            {
                // Assert.
                Assert.AreEqual(MinimumPasswordLength, exception.MinimumLength);
            }
        }

        /// <summary>
        /// Ensures <see cref="PasswordValidationService.ValidatePassword"/> throws a
        /// <see cref="PasswordMinimumNonAlphaNumericException"/> when the provided password is missing
        /// non-alphanumeric characters.
        /// </summary>
        [TestMethod]
        public void ValidatePassword_InsufficientNonAlphaNumeric_Throws()
        {
            // Arrange.
            var passwordMissingNonAlphaNumeric = PasswordValidationService.NonAlphanumericRegex.Replace(
                ValidPassword, string.Empty);
            var passwordValidationService = GetPasswordValidationService();

            try
            {
                // Act.
                passwordValidationService.ValidatePassword(passwordMissingNonAlphaNumeric);
                Assert.Fail($"{nameof(PasswordMinimumNonAlphaNumericException)} not thrown.");
            }
            catch (PasswordMinimumNonAlphaNumericException exception)
            {
                // Assert.
                Assert.AreEqual(MinimumNonAlphaNumericCharacters, exception.MinimumNonAlphaCharacters);
            }
        }

        /// <summary>
        /// Gets a prepared <see cref="PasswordValidationService"/> using mocked services.
        /// </summary>
        /// <returns>Prepared service.</returns>
        private static PasswordValidationService GetPasswordValidationService()
        {
            var mockMembershipService = new Mock<IMembershipService>();

            mockMembershipService
                .Setup(membershipService => membershipService.GetMinimumPasswordLength())
                .Returns(MinimumPasswordLength);
            mockMembershipService
                .Setup(membershipService => membershipService.GetMinimumNonAlphaNumericCharacters())
                .Returns(MinimumNonAlphaNumericCharacters);

            return new PasswordValidationService(mockMembershipService.Object);
        }
    }
}
