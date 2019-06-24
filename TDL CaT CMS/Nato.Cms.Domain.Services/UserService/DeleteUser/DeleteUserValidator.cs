using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser
{
    /// <summary>
    /// Validator for deleting a <see cref="User"/>.
    /// </summary>
    public class DeleteUserValidator : IDeleteUserRequestValidator
    {
        /// <summary>
        /// Validators to validate that the user is able to be deleted.
        /// </summary>
        private readonly IEnumerable<IDeleteUserValidator> _validators;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserValidator"/> class.
        /// </summary>
        /// <param name="validators">Validators to validate that the user is able to be deleted.</param>
        public DeleteUserValidator(IEnumerable<IDeleteUserValidator> validators)
        {
            _validators = validators
                ?? throw new ArgumentNullException(nameof(validators), "Cannot be null");
        }

        /// <summary>
        /// Method for ensuring that all the validators return true for each of their respective IsValid() methods.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> can be deleted.</returns>
        public bool CanUserBeDeleted(User user)
        {
            return _validators
                .All(validator => validator.CanBeDeleted(user));
        }
    }
}
