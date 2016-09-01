using System;
using System.Text.RegularExpressions;
using System.Web.Security;
using Nato.Cms.Domain.Services.UserService.Exceptions.PasswordValidation;

namespace Nato.Cms.Domain.Services.UserService.AspNet.MembershipService
{
    /// <summary>
    /// Service for interacting with the ASP.NET Membership provider.
    /// </summary>
    public class AspMembershipService : IMembershipService
    {
        /// <summary>
        /// Gets the currently logged in ASP.NET Membership user.
        /// </summary>
        /// <returns>MembershipUser if user is logged in, null otherwise.</returns>
        public MembershipUser GetUser()
        {
            return Membership.GetUser();
        }

        /// <summary>
        /// Gets a user from the ASP.NET Membership database.
        /// </summary>
        /// <param name="userName">The user name of the user to get.</param>
        /// <returns>MembershipUser if user is found, null otherwise.</returns>
        public MembershipUser GetUser(string userName)
        {
            return Membership.GetUser(userName);
        }

        /// <summary>
        /// Gets a user from the ASP.NET membership database by their unique key.
        /// </summary>
        /// <param name="providerUserKey">The key of the user to get.</param>
        /// <returns>The user if the passed key exists, null otherwise.</returns>
        public MembershipUser GetUser(object providerUserKey)
        {
            var membershipUser = default(MembershipUser);

            if (providerUserKey != null)
            {
                membershipUser = Membership.GetUser(providerUserKey);
            }

            return membershipUser;
        }

        /// <summary>
        /// Creates a new ASP.NET Membership user.
        /// </summary>
        /// <param name="userName">The user name of the new user.</param>
        /// <param name="password">The password for the new user.</param>
        /// <param name="email">The email address of the new user.</param>
        /// <returns>MembershipUser of the new user, on null if the user failed to create.</returns>
        public MembershipUser CreateUser(string userName, string password, string email)
        {
            return Membership.CreateUser(userName, password, email);
        }

        /// <summary>
        /// Deletes an ASP.NET Membership user.
        /// </summary>
        /// <param name="userName">The user name of the user to delete.</param>
        /// <returns>True on successful deletion, false otherwise.</returns>
        public bool DeleteUser(string userName)
        {
            return Membership.DeleteUser(userName);
        }

        /// <summary>
        /// Validates that the provided username and password combination is correct.
        /// </summary>
        /// <param name="userName">The user name of the user being validated.</param>
        /// <param name="password">The password for the user being validated.</param>
        /// <returns>True if valid, false if username and/or password is incorrect.</returns>
        public bool ValidatePassword(string userName, string password)
        {
            return Membership.ValidateUser(userName, password);
        }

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
        public void ChangePassword(MembershipUser membershipUser, string oldPassword, string newPassword)
        {
            try
            {
                if (!membershipUser.ChangePassword(oldPassword, newPassword))
                {
                    throw new MembershipPasswordException("ASP.NET membership was unable to change the password.");
                }
            }
            catch (ArgumentException exception)
            {
                // Appears to be thrown on password requirements not being met.
                throw new PasswordRequirementException(exception.Message);
            }
        }

        /// <summary>
        /// Reset a users password to a new one provided.
        /// </summary>
        /// <param name="membershipUser">The Membership User to change the password for.</param>
        /// <param name="newPassword">The new password to use.</param>
        /// <exception cref="MembershipPasswordException">If the password reset fails.</exception>
        public void ResetPassword(MembershipUser membershipUser, string newPassword)
        {
            if (membershipUser != null)
            {
                if (!membershipUser.ChangePassword(membershipUser.ResetPassword(), newPassword))
                {
                    throw new MembershipPasswordException("ASP.NET membership was unable to change the password.");
                }
            }
        }

        /// <summary>
        /// Gets the minimum length that passwords must meet.
        /// </summary>
        /// <returns>Minimum length that passwords must meet.</returns>
        public int GetMinimumPasswordLength()
        {
            return Membership.Provider.MinRequiredPasswordLength;
        }

        /// <summary>
        /// Gets the minimum number of non-alphanumeric characters that password must contain.
        /// </summary>
        /// <returns>Minimum number of non-alphanumeric characters that password must contain.</returns>
        public int GetMinimumPasswordNonAlphaNumericCharacters()
        {
            return Membership.Provider.MinRequiredNonAlphanumericCharacters;
        }

        /// <summary>
        /// Gets <see cref="Regex"/> that passwords must match to be valid.
        /// </summary>
        /// <returns><see cref="Regex"/> that passwords must match to be valid.</returns>
        public Regex GetPasswordStrengthRegex()
        {
            return new Regex(Membership.Provider.PasswordStrengthRegularExpression);
        }
    }
}
