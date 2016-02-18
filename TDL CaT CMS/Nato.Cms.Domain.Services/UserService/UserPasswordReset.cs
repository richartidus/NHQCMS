using System;
using System.Linq;
using Nato.Cms.Common.Logging;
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
        /// Access to the <see cref="ILogger"/>.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Access to the <see cref="UnitOfWork"/>.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserPasswordReset"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages.</param>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        public UserPasswordReset(
            ILogger logger,
            UnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Send a password reset Email to a given email address.
        /// </summary>
        /// <param name="email">The email address to send the password to.</param>
        public void SendPasswordResetEmail(string email, Guid key, DateTime logTime)
        {
            // check if user exists
            var userToResetPasswordFor = _unitOfWork
                .GetRepository<User>()
                .Get(user => user.Email == email)
                .FirstOrDefault();

            if (userToResetPasswordFor == null)
            {
                throw new UserNotFoundException();
            }

            // generate something that is stored in the database

            // with a timestamp

            // sends email 
        }
    }
}
