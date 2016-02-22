using System;
using System.Linq;
using Nato.Cms.Domain.Repositories;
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
        /// Access to the <see cref="UnitOfWork"/>.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserPasswordReset"/> class.
        /// </summary>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        public UserPasswordReset(
            UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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
            // check if user exists
            var userToResetPasswordFor = _unitOfWork
                .GetRepository<User>()
                .Get(user =>
                    string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
                .FirstOrDefault();

            if (userToResetPasswordFor == null)
            {
                throw new UserNotFoundException();
            }

            // add reset period to log time.


            // generate something that is stored in the database
            var passwordResetLog = new PasswordReset(key, time);
            _unitOfWork.GetRepository<PasswordReset>().Save(passwordResetLog);



            // sends email 
        }
    }
}
