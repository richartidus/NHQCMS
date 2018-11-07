using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.PermissionService;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Validator for checking to see if the given <see cref="User"/> is the <see cref="ImsDocument.OriginatingUser"/>.
    /// </summary>
    public class DeleteUserDocumentOriginatorValidator : BaseDeleteUserValidator
    {
        /// <summary>
        /// Permission checker to check for <see cref="Permission"/>s.
        /// </summary>
        private readonly IPermissionChecker _permissionChecker;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentOriginatorValidator"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="permissionChecker">Permission checker to check for <see cref="Permission"/>s.</param>
        public DeleteUserDocumentOriginatorValidator(
            UnitOfWork unitOfWork,
            IPermissionChecker permissionChecker)
            : base(unitOfWork)
        {
            _permissionChecker = permissionChecker
                ?? throw new ArgumentNullException(nameof(permissionChecker), "Cannot be null");
        }

        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> is the <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is not the <see cref="ImsDocument.OriginatingUser"/>.</returns>
        public override bool IsValid(User user)
        {
            return UnitOfWork.GetRepository<ImsDocument>()
                .Get()
                .Any(document => document.OriginatingUser != user);
        }

        /// <summary>
        /// Method for getting all the eligible <see cref="User"/>s to be assigned as the new <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        /// <param name="imsDocument">The <see cref="ImsDocument"/> to assign a new <see cref="ImsDocument.OriginatingUser"/> to.</param>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>A list of eligible <see cref="User"/>s to be the new <see cref="ImsDocument.OriginatingUser"/>.</returns>
        public List<User> GetUsersForNewDocumentOriginator(ImsDocument imsDocument, User user)
        {
            var returnResult = new List<User>();
            var eligibleUsers = UnitOfWork.GetRepository<User>().Get()
                .Where(usr => usr.Id != user.Id &&
                usr.GetUserOwner().Id == imsDocument.Originator.Id)
                .ToList();

            if (RoleHasDocumentPermission(PermissionRole.Administrator))
            {
                returnResult.AddRange(eligibleUsers
                    .Where(usr => usr.Accounts.Any(account => account.Role == AccountRole.Administrator &&
                    account.Status == AccountStatus.Activated)));
            }

            if (RoleHasDocumentPermission(PermissionRole.GroupManager))
            {
                returnResult.AddRange(eligibleUsers
                    .Where(usr => usr.Accounts.Any(account => account.Role == AccountRole.GroupManager &&
                    account.Status == AccountStatus.Activated)));
            }

            if (RoleHasDocumentPermission(PermissionRole.HeadOfDelegation))
            {
                returnResult.AddRange(eligibleUsers
                    .Where(usr => usr.Accounts.Any(account => account.Role == AccountRole.HeadOfDelegation &&
                    account.Status == AccountStatus.Activated)));
            }

            if (RoleHasDocumentPermission(PermissionRole.User))
            {
                returnResult.AddRange(eligibleUsers
                    .Where(usr => usr.Accounts.Any(account => account.Role == AccountRole.User &&
                    account.Status == AccountStatus.Activated)));
            }

            return returnResult;
        }

        /// <summary>
        /// Validates that the new <see cref="User"/> being assigned meets the criteria to be assigned to the <see cref="ImsDocument"/>.
        /// </summary>
        /// <param name="imsDocument">The <see cref="ImsDocument"/> that the new <see cref="User"/> is being assigned to.</param>
        /// <param name="user">The <see cref="User"/> being assigned to the <see cref="ImsDocument"/>.</param>
        public void ValidateNewUserAssigned(ImsDocument imsDocument, User user)
        {
            var eligibleUsers = GetUsersForNewDocumentOriginator(imsDocument, imsDocument.OriginatingUser);

            if (eligibleUsers.Contains(user) == false)
            {
                throw new InvalidUserAssignedException("The user is not valid to be the new document originator", nameof(user));
            }
        }

        /// <summary>
        /// Method for getting all the <see cref="ImsDocument"/>s where the given <see cref="User"/> is the <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get all the <see cref="ImsDocument"/>s for.</param>
        /// <returns>A list of <see cref="ImsDocument"/>s where the given <see cref="User"/> is the <see cref="ImsDocument.OriginatingUser"/>.</returns>
        public IEnumerable<ImsDocument> GetOriginatorsDocuments(User user)
        {
            return UnitOfWork.GetRepository<ImsDocument>()
                .Get()
                .Where(document => document.OriginatingUser == user);
        }

        /// <summary>
        /// Method for checking to see if the given <see cref="PermissionRole"/> has the correct permissions to be the new <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        /// <param name="role">The <see cref="PermissionRole"/> to check the permissions for.</param>
        /// <returns>True if the <see cref="PermissionRole"/> has <see cref="Permission"/>.</returns>
        private bool RoleHasDocumentPermission(PermissionRole role)
        {
            var permissionsToValidate = new List<bool>()
            {
                _permissionChecker.RoleHasPermission(role, Permission.CheckOutInDgwmDraft),
                _permissionChecker.RoleHasPermission(role, Permission.CreateDgwmDocument),
                _permissionChecker.RoleHasPermission(role, Permission.NewDgwmDocumentRevision),
                _permissionChecker.RoleHasPermission(role, Permission.ViewDgwmDraft),
                _permissionChecker.RoleHasPermission(role, Permission.ViewPublishedDgwmDocumentMetadata),
                _permissionChecker.RoleHasPermission(role, Permission.ViewPublishedDgwmDocumentRevision)
            };

            return permissionsToValidate.TrueForAll(perm => perm);
        }
    }
}
