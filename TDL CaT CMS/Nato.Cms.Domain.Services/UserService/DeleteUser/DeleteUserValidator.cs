using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser
{
    /// <summary>
    /// Validator for deleting a <see cref="User"/>.
    /// </summary>
    public class DeleteUserValidator
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserValidator"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public DeleteUserValidator(
            UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null");
            }

            GlobalRoleValidator = new DeleteUserGlobalRoleValidator(unitOfWork);
        }

        /// <summary>
        /// Gets the validator for the <see cref="CmsGlobalRole"/>.
        /// </summary>
        public DeleteUserGlobalRoleValidator GlobalRoleValidator { get; private set; }

        /// <summary>
        /// Checks whether the given <see cref="User"/> is a <see cref="CmsGlobalRole"/> holder.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is a <see cref="CmsGlobalRole"/> holder.</returns>
        public bool CanUserBeDeleted(User user)
        {
            return GlobalRoleValidator.IsValid(user);
        }
    }
}
