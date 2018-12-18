using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Validator to ensure that the user being deleted is not last group manager of any <see cref="Group"/>.
    /// </summary>
    public class DeleteUserLastGroupManagerValidator : BaseDeleteUserValidator, IDeleteUserValidator, IDeleteUserLastGroupManagerValidator
    {
        /// <summary>
        /// Service for interaction with <see cref="Group"/>.
        /// </summary>
        private readonly IGroupService _groupService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastGroupManagerValidator"/> class.
        /// </summary>
        /// <param name="groupService">Group service.</param>
        public DeleteUserLastGroupManagerValidator(IGroupService groupService)
        {
            _groupService = groupService
                ?? throw new ArgumentNullException(nameof(groupService), "Cannot be null");
        }

        /// <summary>
        /// Method for checking  if the current <see cref="User"/> is not last manager of the <see cref="Group"/>.
        /// </summary>
        /// <param name="user">User being deleted.</param>
        /// <returns>Returns true if <see cref="User"/> is not the last manager of the <see cref="Group"/>.</returns>
        public override bool IsValid(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "Cannot be null");
            }

            if (user.Accounts.Count == 0
                || user.Accounts == null
                || user.Accounts
                .Any(a => (a.Role == Models.Enums.AccountRole.GroupManager
                && a.Status == Models.Enums.AccountStatus.Activated) == false))
            {
                return true;
            }
            else
            {
                var managerAccounts = user.Accounts
                    .Where(a => a.Status == Models.Enums.AccountStatus.Activated
                        && a.Role == Models.Enums.AccountRole.GroupManager).ToList();
                var groups = managerAccounts
                    .Select(g => g.Group);
                foreach (var group in groups)
                {
                    if (group.Accounts
                        .Count(a => a.Role == Models.Enums.AccountRole.GroupManager) < 2)
                    {
                        return false;
                    }
                }

                return true;
            }
        }
    }
}
