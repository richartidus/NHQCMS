using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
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
        /// <param name="accountRole">Account role to save.</param>
        public void SaveRole(AdditionalAccountRole accountRole)
        {
            var accountToModify = default(Account);
            if (accountRole.UserId.HasValue)
            {
                accountToModify = AssociateRoleToAccount(accountRole);
            }
            else
            {
                accountToModify = UnassociateRoleToAccount(accountRole);
            }

            _unitOfwork.GetRepository<Account>().Save(accountToModify);
        }

        /// <summary>
        /// Unassociate an <see cref="AccountRole"/> from a <see cref="Account"/>.
        /// </summary>
        /// <param name="accountRole">Role to associate to an <see cref="Account"/>.</param>
        /// <returns><see cref="Account"/> with the <see cref="AccountRole"/> unassociated.</returns>
        private Account UnassociateRoleToAccount(AdditionalAccountRole accountRole)
        {
            var accountToModify = accountRole.Group.Accounts
                    .FirstOrDefault(account => account.AdditionalRole == accountRole.Role);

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
            var accountToModify = accountRole.Group.Accounts.FirstOrDefault(account => account.User.Id == accountRole.UserId);

            if (accountToModify != null)
            {
                accountToModify.AdditionalRole = accountRole.Role;
            }

            return accountToModify;
        }
    }
}
