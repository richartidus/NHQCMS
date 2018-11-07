using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.PermissionService;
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
        /// <param name="permissionChecker">Permission checker to check for <see cref="Permission"/>s.</param>
        public DeleteUserValidator(
            UnitOfWork unitOfWork,
            IPermissionChecker permissionChecker)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null");
            }

            GlobalRoleValidator = new DeleteUserGlobalRoleValidator(unitOfWork);
            DocumentOriginatorValidator = new DeleteUserDocumentOriginatorValidator(unitOfWork, permissionChecker);
        }

        /// <summary>
        /// Gets the <see cref="DeleteUserGlobalRoleValidator"/> for the <see cref="CmsGlobalRole"/>.
        /// </summary>
        public DeleteUserGlobalRoleValidator GlobalRoleValidator { get; private set; }

        /// <summary>
        /// Gets the <see cref="DeleteUserDocumentOriginatorValidator"/> for the <see cref="ImsDocument.OriginatingUser"/> check.
        /// </summary>
        public DeleteUserDocumentOriginatorValidator DocumentOriginatorValidator { get; private set; }

        /// <summary>
        /// Method for ensuring that all the validators return true for each of their respective <see cref="BaseDeleteUserValidator.IsValid(User)"/> methods.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> can be deleted.</returns>
        public bool CanUserBeDeleted(User user)
        {
            return GlobalRoleValidator.IsValid(user) &&
                DocumentOriginatorValidator.IsValid(user);
        }
    }
}
