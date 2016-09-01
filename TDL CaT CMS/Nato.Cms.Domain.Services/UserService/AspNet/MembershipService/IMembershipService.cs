using System;
using System.Text.RegularExpressions;
using System.Web.Security;

namespace Nato.Cms.Domain.Services.UserService.AspNet.MembershipService
{
    /// <summary>
    /// Interface for the MembershipService.
    /// </summary>
    public interface IMembershipService
    {
        /// <summary>
        /// Gets the currently logged in ASP.NET Membership user.
        /// </summary>
        /// <returns>MembershipUser if user is logged in, null otherwise.</returns>
        MembershipUser GetUser();

        /// <summary>
        /// Gets a user from the ASP.NET Membership database.
        /// </summary>
        /// <param name="userName">The user name of the user to get.</param>
        /// <returns>MembershipUser if user is found, null otherwise.</returns>
        MembershipUser GetUser(string userName);

        /// <summary>
        /// Gets a user from the ASP.NET membership database by their unique key.
        /// </summary>
        /// <param name="providerUserKey">The key of the user to get.</param>
        /// <returns>The user if the passed key exists, null otherwise.</returns>
        MembershipUser GetUser(object providerUserKey);

        /// <summary>
        /// Creates a new ASP.NET Membership user.
        /// </summary>
        /// <param name="userName">The user name of the new user.</param>
        /// <param name="password">The password for the new user.</param>
        /// <param name="email">The email address of the new user.</param>
        /// <returns>MembershipUser of the new user, on null if the user failed to create.</returns>
        MembershipUser CreateUser(string userName, string password, string email);

        /// <summary>
        /// Deletes an ASP.NET Membership user.
        /// </summary>
        /// <param name="userName">The user name of the user to delete.</param>
        /// <returns>True on successful deletion, false otherwise.</returns>
        bool DeleteUser(string userName);

        /// <summary>
        /// Validates that the provided username and password combination is correct.
        /// </summary>
        /// <param name="userName">The user name of the user being validated.</param>
        /// <param name="password">The password for the user being validated.</param>
        /// <returns>True if valid, false if username and/or password is incorrect.</returns>
        bool ValidatePassword(string userName, string password);

        /// <summary>
        /// Changes the password for the underlying ASP.NET membership user.
        /// </summary>
        /// <param name="membershipUser">The Membership User to change the password for.</param>
        /// <param name="oldPassword">The users current password.</param>
        /// <param name="newPassword">The users new password.</param>
        /// <exception cref="MembershipPasswordException">
        /// Thrown when the password could not be updated.
        /// Can be caused by an invalid current password or new password or an ASP.NET error.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the passed passwords does not meet the necessary requirements.
        /// </exception>
        void ChangePassword(MembershipUser membershipUser, string oldPassword, string newPassword);

        /// <summary>
        /// Reset a users password to a new one provided.
        /// </summary>
        /// <param name="membershipUser">The Membership User to change the password for.</param>
        /// <param name="newPassword">The new password to use.</param>
        /// <exception cref="MembershipPasswordException">If the password reset fails.</exception>
        void ResetPassword(MembershipUser membershipUser, string newPassword);

        /// <summary>
        /// Gets the minimum length that passwords must meet.
        /// </summary>
        /// <returns>Minimum length that passwords must meet.</returns>
        int GetMinimumPasswordLength();

        /// <summary>
        /// Gets the minimum number of non-alphanumeric characters that password must contain.
        /// </summary>
        /// <returns>Minimum number of non-alphanumeric characters that password must contain.</returns>
        int GetMinimumPasswordNonAlphaNumericCharacters();

        /// <summary>
        /// Gets <see cref="Regex"/> that passwords must match to be valid.
        /// </summary>
        /// <returns><see cref="Regex"/> that passwords must match to be valid.</returns>
        Regex GetPasswordStrengthRegex();
    }
}
