using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.GroupServices.AdditionalRolesService
{
    /// <summary>
    /// Service for interaction with the additional roles within a <see cref="Group"/>.
    /// </summary>
    public class AdditionalAccountRoleService : BaseDbEntityService<AdditionalAccountRole>, IAdditionalAccountRoleService
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfwork;

        /// <summary>
        /// The service for interaction with <see cref="User"/> entities.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdditionalAccountRoleService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="userService">Service for interaction with users.</param>
        public AdditionalAccountRoleService(UnitOfWork unitOfWork, IUserService userService)
            : base(unitOfWork)
        {
            userService.EnsureNotNull(nameof(userService));
            unitOfWork.EnsureNotNull(nameof(unitOfWork));

            _unitOfwork = unitOfWork;
            _userService = userService;
        }

        /// <summary>
        /// Retrieve an <see cref="AdditionalAccountRole"/> via its <see cref="AdditionalRole"/>.
        /// </summary>
        /// <param name="role">The <see cref="AdditionalRole"/> being used.</param>
        /// <returns>A <see cref="AdditionalAccountRole"/>, retrieved via its <see cref="AdditionalRole"/>.</returns>
        public AdditionalAccountRole GetRole(AdditionalRole role)
        {
            var accountRole = GetAll().SingleOrDefault(additionalRole => additionalRole.Role == role);
            if (accountRole == null)
            {
                throw new EntityNotFoundException("Additional Role not found.");
            }

            return accountRole;
        }

        /// <summary>
        /// Saves the provided <see cref="AdditionalAccountRole"/> to the database.
        /// </summary>
        /// <param name="accountRoleModel">Account role to save.</param>
        public void SaveRole(AccountAdditionalRole accountRoleModel)
        {
            if (accountRoleModel != null)
            {
                RemoveRoleFromAccountsWithinGroup(accountRoleModel.Group, accountRoleModel.Role);
                AssociateRoleToAccount(accountRoleModel);
            }
            else
            {
                RemoveRoleFromAccountsWithinGroup(accountRoleModel.Group, accountRoleModel.Role);
            }
        }

        /// <summary>
        /// Saves the provided <see cref="AccountAdditionalRole"/> entities to the database.
        /// </summary>
        /// <param name="users">The users to save.</param>
        /// <param name="group">The group the account roles are for.</param>
        /// <param name="role">The role the users are saving the role for.</param>
        public void SaveRoles(IEnumerable<User> users, Group group, AdditionalRole role)
        {
            if (users.Any())
            {
                RemoveRoleFromAccountsWithinGroup(group, role);
                foreach (var user in users)
                {
                    AssociateRoleToAccount(new AccountAdditionalRole(group, user, role));
                }
            }
            else
            {
                RemoveRoleFromAccountsWithinGroup(group, role);
            }
        }

        /// <summary>
        /// Return the search result for a <see cref="User"/> within a <see cref="Group"/>.
        /// </summary>
        /// <param name="group">Group to find <see cref="User"/> within.</param>
        /// <param name="additionalRole">The role that is being search for.</param>
        /// <param name="searchTerm">The search term to search with.</param>
        /// <returns>The search result using the provided search term.</returns>
        public IEnumerable<User> SearchUsersForRole(Group group, AdditionalRole additionalRole, string searchTerm)
        {
            const int maxSearchResults = 100;

            var users = _userService
                .SearchUsersInGroup(group, searchTerm)
                .Where(user => user.Accounts.FirstOrDefault(account => account.Group.Id == group.Id).AdditionalAccountRole.Role == additionalRole ||
                    user.Accounts.FirstOrDefault(account => account.Group.Id == group.Id).AdditionalAccountRole == null)
                .Take(maxSearchResults)
                .OrderBy(user => user.LastName)
                .ThenBy(user => user.FirstName)
                .ToList();

            return users;
        }

        /// <summary>
        /// Retrieve the <see cref="User"/> to be assigned to a <see cref="AccountAdditionalRole"/>.
        /// </summary>
        /// <param name="group"><see cref="Group"/> that the <see cref="User"/> is going to be assigned a <see cref="AccountAdditionalRole"/> for.</param>
        /// <param name="userId">The Id of the <see cref="User"/> that is going to be assigned </param>
        /// <returns><see cref="User"/> to be assigned to a <see cref="AccountAdditionalRole"/>.</returns>
        /// <exception cref="UnauthorizedAccessException">Thrown if the <see cref="User"/> requested is not a member of the <see cref="Group"/>.</exception>
        public User GetUserForRole(Group group, int userId)
        {
            var user = _userService.Get(userId);

            if (user.GetActiveGroups().Contains(group) == false)
            {
                throw new UnauthorizedAccessException("User is not a member of the provided group.");
            }

            return user;
        }

        /// <summary>
        /// Unassociate an <see cref="AccountRole"/> from all of the <see cref="Account"/> elements within a group.
        /// </summary>
        /// <param name="group">The group to remove accounts from.</param>
        /// <param name="additionalRole">The additional role that is to remove accounts for.</param>
        private void RemoveRoleFromAccountsWithinGroup(Group group, AdditionalRole additionalRole)
        {
            var accountsToModify = group.Accounts
                    .Where(account => account.AdditionalAccountRole?.Role == additionalRole);

            foreach (var account in accountsToModify)
            {
                account.AdditionalAccountRole = null;
            }

            _unitOfwork.GetRepository<Group>().Save(group);
        }

        /// <summary>
        /// Associate an <see cref="AccountRole"/> to a <see cref="Account"/>.
        /// </summary>
        /// <param name="accountRole">Role to associate to an <see cref="Account"/>.</param>
        private void AssociateRoleToAccount(AccountAdditionalRole accountRole)
        {
            ValidateAccountModel(accountRole);
            var accountToModify = accountRole.Group.Accounts.FirstOrDefault(account => account.User.Id == accountRole.User.Id);

            if (accountToModify != null)
            {
                var additionalAccountRole = GetRole(accountRole.Role);
                accountToModify.AdditionalAccountRole = additionalAccountRole;
            }

            _unitOfwork.GetRepository<Account>().Save(accountToModify);
        }

        /// <summary>
        /// Validate that the provided model is in a valid state.
        /// </summary>
        /// <param name="accountRole">Account role model to validate.</param>
        private void ValidateAccountModel(AccountAdditionalRole accountRole)
        {
            var modelErrors = new Dictionary<string, string>();

            ValidateUser(accountRole, modelErrors);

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
        private void ValidateUser(AccountAdditionalRole accountRole, Dictionary<string, string> modelErrors)
        {
            var user = accountRole.User;
            if (user != null)
            {
                if (accountRole.Group.IsActive(user) == false)
                {
                    modelErrors.Add($"{nameof(User)}-{user.Id}", "User does not have a valid account within the group.");
                }

                var otherRoleAccount = accountRole.Group.Accounts
                    .FirstOrDefault(account => account.User.Id == user.Id
                    && account.AdditionalAccountRole != null
                    && account.AdditionalAccountRole.Role != accountRole.Role);

                if (otherRoleAccount != null)
                {
                    var roleName = EnumHelper.GetValueDisplayName<AdditionalRole>(otherRoleAccount.AdditionalAccountRole?.Role);
                    modelErrors.Add($"{nameof(User)}-{user.Id}", $"User is already associated to role '{roleName}'.");
                }
            }
        }
    }
}
