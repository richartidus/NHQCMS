using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Validator to ensure that the user being deleted is not last head of delegation of any <see cref="Group"/>.
    /// </summary>
    public class DeleteUserLastHeadOfDelegationValidator : BaseDeleteUserValidator, IDeleteUserValidator, IDeleteUserLastHeadOfDelegationValidator
    {
        /// <summary>
        /// Service for interaction with <see cref="Group"/> entities.
        /// </summary>
        private readonly IGroupService _groupService;

        /// <summary>
        /// Service for interaction with <see cref="Account"/> entities.
        /// </summary>
        private readonly IAccountService _accountService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastHeadOfDelegationValidator"/> class.
        /// </summary>
        /// <param name="groupService">Group service.</param>
        /// <param name="accountService">Account service.</param>
        public DeleteUserLastHeadOfDelegationValidator(IGroupService groupService, IAccountService accountService)
        {
            _groupService = groupService
                ?? throw new ArgumentNullException(nameof(groupService), "Cannot be null");
            _accountService = accountService
                ?? throw new ArgumentNullException(nameof(accountService), "Cannot be null");
        }

        /// <summary>
        /// Method for checking if the current <see cref="User"/> is not last <see cref="AccountRole.HeadOfDelegation"/> of any <see cref="Group"/>.
        /// </summary>
        /// <param name="user">User being deleted.</param>
        /// <returns>Returns true if <see cref="User"/> is not the last <see cref="AccountRole.HeadOfDelegation"/> of any <see cref="Group"/>.</returns>
        public override bool IsValid(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "Cannot be null");
            }

            if (user.Accounts.Count == 0
                || user.Accounts == null
                || user.Accounts
                .Any(a => (a.Role == AccountRole.HeadOfDelegation
                && a.Status == AccountStatus.Activated) == false))
            {
                return true;
            }
            else
            {
                var groups = _accountService.GetGroupsWithLastInRoleForUser(user, AccountRole.HeadOfDelegation);
                foreach (var group in groups)
                {
                    if (group.Accounts
                        .Count(a => a.Role == AccountRole.HeadOfDelegation) == 1)
                    {
                        return false;
                    }
                }

                return true;
            }
        }
    }
}
