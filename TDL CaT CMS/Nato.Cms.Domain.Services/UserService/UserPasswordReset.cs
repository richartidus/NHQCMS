using System;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Web.Security;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Domain.Services.UserSessionService.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.Domain.Services.UserService
{
    /// <summary>
    /// Responsible for resetting a user's password.
    /// </summary>
    public class UserPasswordReset
    {
        /// <summary>
        /// Password reset timeout.
        /// </summary>
        private const int PasswordResetTime = 30;

        /// <summary>
        /// Access to the <see cref="UnitOfWork"/>.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Sends emails.
        /// </summary>
        private readonly IMailHandler _mailHandler;

        /// <summary>
        /// Service for generating URLs.
        /// </summary>
        private readonly IUrlService _urlService;

        /// <summary>
        /// Service for logging.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Service for memberships.
        /// </summary>
        private readonly IMembershipService _membershipService;

        /// <summary>
        /// A builder for the body of the email to be sent.
        /// </summary>
        private readonly StringBuilder _emailBodyBuilder = new StringBuilder();

        /// <summary>
        /// Service for interaction with <see cref="UserSession"/> entities.
        /// </summary>
        private readonly IUserSessionService _userSessionService;

        /// <summary>
        /// The key that identifies the password reset request.
        /// </summary>
        private string _key;

        /// <summary>
        /// The user that has requested the password reset.
        /// </summary>
        private User _user;

        /// <summary>
        /// The mail message that is to be sent to the user.
        /// </summary>
        private MailMessage _mailMessage;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserPasswordReset"/> class.
        /// </summary>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        /// <param name="mailHandler">Mail handler.</param>
        /// <param name="urlService">Service for creating URLs.</param>
        /// <param name="logger">Service for logging.</param>
        /// <param name="membershipService">Service for memberships.</param>
        /// <param name="userSessionService">Service for interaction with <see cref="UserSession"/> entities.</param>
        public UserPasswordReset(
            UnitOfWork unitOfWork,
            IMailHandler mailHandler,
            IUrlService urlService,
            ILogger logger,
            IMembershipService membershipService,
            IUserSessionService userSessionService)
        {
            _unitOfWork = unitOfWork;
            _mailHandler = mailHandler;
            _urlService = urlService;
            _logger = logger;
            _membershipService = membershipService;
            _userSessionService = userSessionService;
        }

        /// <summary>
        /// Send a password reset Email to a given email address.
        /// </summary>
        /// <param name="email">The email address to send the password to.</param>
        /// <param name="key">The unique parameter used in the password reset email.</param>
        /// <param name="time">Time the event was raised.</param>
        /// <exception cref="UserNotFoundException">If an email does not relate to any users.</exception>
        public void SendPasswordResetEmail(string email, string key, DateTime time)
        {
            // check if user exists.
            _user = _unitOfWork
                .GetRepository<User>()
                .Get(user => (user.Email.ToLower() == email.ToLower()))
                .FirstOrDefault();

            if (_user == null)
            {
                throw new UserNotFoundException();
            }

            _key = key;

            // add reset period to log time.
            var scopeTime = time
                .AddMinutes(PasswordResetTime);

            // generate password reset code and store in the database.
            _unitOfWork.GetRepository<PasswordReset>()
                .Save(new PasswordReset(_key, scopeTime, _user));

            // create a mail message.
            _mailMessage = _mailHandler
                .NewMailMessageFromSystem(email);

            PopulateResetPasswordLinkEmailBody();

            // sends email.
            _mailHandler
                .SendMessage(_mailMessage);
        }

        /// <summary>
        /// Check if the key is valid.
        /// </summary>
        /// <param name="key">Key to check.</param>
        /// <returns>True if valid.</returns>
        public bool ValidKey(string key)
        {
            return _unitOfWork
                .GetRepository<PasswordReset>()
                .Get(passwordReset => passwordReset.Key == key &&
                    passwordReset.DateTime >= DateTime.UtcNow)
                .Any();
        }

        /// <summary>
        /// Reset the users password.
        /// </summary>
        /// <param name="password">The password to reset to.</param>
        /// <param name="key">The validation key.</param>
        public void ResetPassword(string password, string key)
        {
            // Perform cleanup of the old keys that have expired.
            CleanupExpiredPasswordResets();

            // Reset users password.
            try
            {
                _user = _unitOfWork.GetRepository<PasswordReset>()
                    .Get(passwordReset => passwordReset.Key == key)
                    .FirstOrDefault()
                    .User;

                var membershipUser = _membershipService.GetUser(_user.AspNetMembershipId);
                _membershipService.ResetPassword(membershipUser, password);

                // Send email letting the user know that their password has been reset.
                _mailMessage = _mailHandler
                    .NewMailMessageFromSystem(_user.Email);

                PopulateYourPasswordHasBeenChangedEmailBody();

                // sends email.
                _mailHandler
                    .SendMessage(_mailMessage);
            }
            catch (ArgumentNullException argumentNullException)
            {
                _logger.Warn(argumentNullException.Message);
            }
            catch (NullReferenceException nullReferenceException)
            {
                _logger.Warn(nullReferenceException.Message);
            }
            catch (MembershipPasswordException membershipPasswordException)
            {
                _logger.Error(membershipPasswordException.Message);
            }
            finally
            {
                // Remove the key so that it cannot be used more than once.
                ExpireCurrentPasswordReset(key);

                // Remove existing user session from the database to invalidate sessions with old password.
                _userSessionService.DeleteAllForUser(_user);
            }
        }

        /// <summary>
        /// Update the password reset to mark it as used.
        /// </summary>
        /// <param name="key">The key relating to the password reset.</param>
        private void ExpireCurrentPasswordReset(string key)
        {
            var currentPasswordReset =
                _unitOfWork.GetRepository<PasswordReset>()
                    .Get(passwordReset => passwordReset.Key == key)
                    .FirstOrDefault();

            if (currentPasswordReset != null)
            {
                currentPasswordReset.Archived = true;
                _unitOfWork.GetRepository<PasswordReset>().Save(currentPasswordReset);
            }
        }

        /// <summary>
        /// Cleanup any password resets that have expired already.
        /// </summary>
        private void CleanupExpiredPasswordResets()
        {
            var expiredResets = _unitOfWork.GetRepository<PasswordReset>()
                .Get(passwordReset => (passwordReset.DateTime < DateTime.UtcNow));

            foreach (var passwordReset in expiredResets)
            {
                passwordReset.Archived = true;
                _unitOfWork.GetRepository<PasswordReset>()
                    .Save(passwordReset);
            }
        }

        /// <summary>
        /// Populates the email body with the URL.
        /// </summary>
        private void PopulateResetPasswordLinkEmailBody()
        {
            _mailMessage.Subject = "Password Reset";
            _emailBodyBuilder.AppendLine(
                $"{_user.FirstName}, please click the link below to reset your NATO CMS password.");
            _emailBodyBuilder.AppendLine(
                _urlService.GetAbsoluteUrl("ResetPassword", "Reset", new { key = _key }));
            _mailMessage.Body = _emailBodyBuilder.ToString();
        }

        /// <summary>
        /// Populates the email body with a notification letting the user know that their password has been changed.
        /// </summary>
        private void PopulateYourPasswordHasBeenChangedEmailBody()
        {
            _mailMessage.Subject = "Your Password Has Been Reset";
            _emailBodyBuilder.AppendLine(
                $"{_user.FirstName}, you have successfully changed your NATO CMS password.");
            _mailMessage.Body = _emailBodyBuilder.ToString();
        }
    }
}
