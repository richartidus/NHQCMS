using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.GroupServices.AdditionalRolesService
{
    /// <summary>
    /// Service for interaction with the additional roles within a <see cref="Group"/>.
    /// </summary>
    public class AdditionalRoleService
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfwork;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdditionalRoleService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public AdditionalRoleService(UnitOfWork unitOfWork)
        {
            unitOfWork.EnsureNotNull(nameof(unitOfWork));
            _unitOfwork = unitOfWork;
        }

        /// <summary>
        /// Saves the provided <see cref="AdditionalAccountRole"/> to the database.
        /// </summary>
        /// <param name="accountRoleModel">Account role to save.</param>
        public void SaveRole(AdditionalAccountRole accountRoleModel)
        {
            ValidateAccountModel(accountRoleModel);

            var accountToModify = default(Account);
            if (accountRoleModel.User != null)
            {
                accountToModify = AssociateRoleToAccount(accountRoleModel);
            }
            else
            {
                accountToModify = UnassociateRoleToAccount(accountRoleModel);
            }

            if (accountToModify != null)
            {
                _unitOfwork.GetRepository<Account>().Save(accountToModify);
            }
        }

        /// <summary>
        /// Unassociate an <see cref="AccountRole"/> from a <see cref="Account"/>.
        /// </summary>
        /// <param name="accountRoleModel">Role to associate to an <see cref="Account"/>.</param>
        /// <returns><see cref="Account"/> with the <see cref="AccountRole"/> unassociated.</returns>
        private Account UnassociateRoleToAccount(AdditionalAccountRole accountRoleModel)
        {
            var accountToModify = accountRoleModel.Group.Accounts
                    .FirstOrDefault(account => account.AdditionalRole == accountRoleModel.Role);

            if (accountToModify != null)
            {
                accountToModify.AdditionalRole = null;
            }

            return accountToModify;
        }

        /// <summary>
        /// Associate an <see cref="AccountRole"/> to a <see cref="Account"/>.
        /// </summary>
        /// <param name="accountRole">Role to associate to an <see cref="Account"/>.</param>
        /// <returns><see cref="Account"/> with the <see cref="AccountRole"/> associated.</returns>
        private Account AssociateRoleToAccount(AdditionalAccountRole accountRole)
        {
            UnassociateRoleToAccount(accountRole);
            var accountToModify = accountRole.Group.Accounts.FirstOrDefault(account => account.User.Id == accountRole.User.Id);

            if (accountToModify != null)
            {
                accountToModify.AdditionalRole = accountRole.Role;
            }

            return accountToModify;
        }

        /// <summary>
        /// Validate that the provided model is in a valid state.
        /// </summary>
        /// <param name="accountRole">Account role model to validate.</param>
        private void ValidateAccountModel(AdditionalAccountRole accountRole)
        {
            var modelErrors = new Dictionary<string, string>();

            ValidateUser(accountRole, modelErrors);
            ValidateAccountRole(accountRole, modelErrors);

            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }

        /// <summary>
        /// Validate that the provided <see cref="User"/> is valid.
        /// </summary>
        /// <param name="accountRole">Account role model containing the <see cref="User"/> to validate.</param>
        /// <param name="modelErrors">Model errors to add to if the model is invalid.</param>
        private void ValidateUser(AdditionalAccountRole accountRole, Dictionary<string, string> modelErrors)
        {
            var user = accountRole.User;

            if (user != null && accountRole.Group.Accounts.Any(
                account => account.User.Id == user.Id
                    && account.Status == AccountStatus.Activated) == false)
            {
                modelErrors.Add(nameof(User), "User does not have a valid account within the group.");
            }
        }

        /// <summary>
        /// Validate that the provided <see cref="AccountRole"/> is valid.
        /// </summary>
        /// <param name="accountRole">Account role model containing the <see cref="AccountRole"/> to validate.</param>
        /// <param name="modelErrors">Model errors to add to if the model is invalid.</param>
        private void ValidateAccountRole(AdditionalAccountRole accountRole, Dictionary<string, string> modelErrors)
        {
            if (accountRole.Role.IsAdditionalRole() == false)
            {
                modelErrors.Add(nameof(AccountRole), "Account role is not a valid additional role.");
            }
        }
    }
}
