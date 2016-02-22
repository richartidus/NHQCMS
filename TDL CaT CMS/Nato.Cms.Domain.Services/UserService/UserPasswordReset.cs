using System;
using System.Linq;
using System.Net.Mail;
using System.Text;
using DocumentFormat.OpenXml.Office2010.PowerPoint;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Models.Domain;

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
        /// Email body.
        /// </summary>
        private readonly StringBuilder _body = new StringBuilder();

        /// <summary>
        /// Local store of the Key.
        /// </summary>
        private string _key;

        /// <summary>
        /// Private store of the User.
        /// </summary>
        private User _user;

        /// <summary>
        /// Private store of the Mail Message.
        /// </summary>
        private MailMessage _mailMessage;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserPasswordReset"/> class.
        /// </summary>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        /// <param name="mailHandler">Mail handler.</param>
        /// <param name="urlService">Service for creating URLs.</param>
        public UserPasswordReset(
            UnitOfWork unitOfWork,
            IMailHandler mailHandler,
            IUrlService urlService)
        {
            _unitOfWork = unitOfWork;
            _mailHandler = mailHandler;
            _urlService = urlService;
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
            time = time
                .AddMinutes(PasswordResetTime);

            // generate password reset code and store in the database.
            _unitOfWork.GetRepository<PasswordReset>()
                .Save(new PasswordReset(_key, time));

            // create a mail message.
            _mailMessage = _mailHandler
                .NewMailMessageFromSystem(email);

            PopulateEmailBody();

            // sends email.
            _mailHandler
                .SendMessage(_mailMessage);
        }

        /// <summary>
        /// Check if the key is valid.
        /// </summary>
        /// <param name="key">Key to check.</param>
        /// <returns>True if valid.</returns>
        public bool ValidateKey(string key)
        {
            return _unitOfWork
                .GetRepository<PasswordReset>()
                .Get(passwordReset => passwordReset.Key == key)
                .Any();
        }

        /// <summary>
        /// Populates the email body with the URL.
        /// </summary>
        private void PopulateEmailBody()
        {
            _body.AppendLine(
                $"{_user.FirstName}, please click the link below to reset your password.");
            _body.AppendLine(
                _urlService.GetAbsoluteUrl("ResetPassword", "Reset", new { key = _key }));
            _mailMessage.Body = _body.ToString();
        }
    }
}
