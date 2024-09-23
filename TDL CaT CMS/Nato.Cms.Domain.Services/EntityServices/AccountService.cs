using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for working with <see cref="Account"/> entities.
    /// </summary>
    public class AccountService : BaseDbEntityService<Account>, IAccountService
    {
        /// <summary>
        /// Service to use to send notifications.
        /// </summary>
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work, for interaction with the database.</param>
        /// <param name="notificationService">Service to use to send notifications.</param>
        public AccountService(UnitOfWork unitOfWork, INotificationService notificationService)
            : base(unitOfWork)
        {
            if (notificationService == null)
            {
                throw new ArgumentNullException(nameof(notificationService));
            }

            _notificationService = notificationService;
        }

        /// <summary>
        /// Method for deleting all the <see cref="Account"/>s of the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to delete all the <see cref="Account"/>s for.</param>
        public void DeleteAll(User user)
        {
            user.EnsureNotNull(nameof(user));
            user
                .Accounts
                .ToList()
                .ForEach(account => Delete(account));
        }

        /// <summary>
        /// Deletes an <see cref="Account"/> from the repository.
        /// </summary>
        /// <param name="account"><see cref="Account"/> to delete.</param>
        public void Delete(Account account)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    DeleteAccount(account);
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Delete an account, specifying a new <see cref="AccountRole.HeadOfDelegation"/> for the participating entity.
        /// </summary>
        /// <param name="accountToDelete">Account that is being deleted.</param>
        /// <param name="userAccount">The new account to convert into a <see cref="AccountRole.HeadOfDelegation"/>.</param>
        public void DeleteWithNewHod(Account accountToDelete, Account userAccount)
        {
            if (accountToDelete == null)
            {
                throw new ArgumentNullException(nameof(accountToDelete), $"");
            }

            if (userAccount == null)
            {
                throw new ArgumentNullException(nameof(userAccount), $"The new Head of Delegation account cannot be null.");
            }

            ValidateNewHod(accountToDelete, userAccount);
            using (var transaction = UnitOfWork.GetRepository<Account>().BeginTransaction())
            {
                try
                {
                    var outgoingUser = accountToDelete.User;

                    DeleteAccount(accountToDelete);
                    userAccount.Role = AccountRole.HeadOfDelegation;
                    // UnitOfWork.GetRepository<Account>().Save(userAccount);

                    // NotifyUserOfAccountRoleChange(userAccount, outgoingUser, AccountRole.HeadOfDelegation);

                    /*
                    var accountsToNotify = UnitOfWork.GetRepository<Account>()
                        .Get(account => account.Group.Id == userAccount.Group.Id
                            && (account.User.Nationality.Id == userAccount.User.Nationality.Id
                            || (account.User.Nationality.Id != userAccount.User.Nationality.Id
                                && account.Role == AccountRole.GroupManager)));
                    */

                    var accountsToNotify = UnitOfWork.GetRepository<Account>()
                        .Get(account => account.Group.Id == userAccount.Group.Id)
                        .ToList()
                        .Where(account => account.User.TryGetDefaultDelegation() == userAccount.User.TryGetDefaultDelegation() || account.Role == AccountRole.GroupManager);

                    foreach (var recipient in accountsToNotify)
                    {
                        // NotifyUsersOfHodChange(recipient, outgoingUser, userAccount.User);
                    }

                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <inheritdoc/>
        public void SafeSilentDelete(Account accountToDelete)
        {
            if (accountToDelete == null)
            {
                throw new ArgumentNullException(nameof(accountToDelete), $"");
            }

            if (!IsLastHodOfParticipatingEntity(accountToDelete))
            {
                using (var transaction = UnitOfWork.GetRepository<Account>().BeginTransaction())
                {
                    try
                    {
                        DeleteAccount(accountToDelete);

                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Assign a new <see cref="AccountRole.HeadOfDelegation"/> for the participating entity.
        /// </summary>
        /// <param name="actioningHodAccountId">The identifier for the <see cref="Account"/> actioning this operation.</param>
        /// <param name="nominatedHodAccountId">The identifier for the <see cref="Account"/> being assigned <see cref="AccountRole.HeadOfDelegation"/>.</param>
        public void AssignHod(int actioningHodAccountId, int nominatedHodAccountId)
        {
            var actioningHod = UnitOfWork.GetRepository<Account>().Get(actioningHodAccountId);
            var nominatedHod = UnitOfWork.GetRepository<Account>().Get(nominatedHodAccountId);
            ValidateNewHod(actioningHod, nominatedHod);

            using (var transaction = UnitOfWork.GetRepository<Account>().BeginTransaction())
            {
                try
                {
                    var actioningUser = actioningHod.User;

                    nominatedHod.Role = AccountRole.HeadOfDelegation;
                    // UnitOfWork.GetRepository<Account>().Save(userAccount);

                    // NotifyUserOfAccountRoleChange(userAccount, outgoingUser, AccountRole.HeadOfDelegation);

                    var accountsToNotify = UnitOfWork.GetRepository<Account>()
                        .Get(account => account.Group.Id == nominatedHod.Group.Id)
                        .ToList()
                        .Where(account => account.User.TryGetDefaultDelegation() == nominatedHod.User.TryGetDefaultDelegation() || account.Role == AccountRole.GroupManager);

                    /*
                    var oldAccountsToNotify = UnitOfWork.GetRepository<Account>()
                            .Get(account => account.Group.Id == nominatedHod.Group.Id
                                && (account.User.Nationality.Id == nominatedHod.User.Nationality.Id
                                || (account.User.Nationality.Id != nominatedHod.User.Nationality.Id
                                    && account.Role == AccountRole.GroupManager)));
                    */

                    foreach (var recipient in accountsToNotify)
                    {
                    // NotifyUsersOfHodChange(recipient, outgoingUser, userAccount.User);
                    }

                    // transaction.Commit();
                }
                catch (Exception)
                {
                    // transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Returns a boolean value as to whether an account is the last active Head of Delegation
        /// for a Participating Entity.
        /// </summary>
        /// <param name="account">
        /// Account to determine whether is the last active Head of Delegation for the <see cref="Account"/>'s
        /// Participating Entity.
        /// </param>
        /// <returns>
        /// Boolean value as to whether the provdied <see cref="Account"/> is the last active Head of Delegation.
        /// </returns>
        public bool IsLastHodOfParticipatingEntity(Account account)
        {
            var activeHods = account.Group.GetActiveHeadOfDelegations(account.User.GetUserOwner());
            return activeHods.Count() == 1 && activeHods.SingleOrDefault(hodAccount => hodAccount.Id == account.Id) != null;
        }

        /// <summary>
        /// Method for returning all accounts where a <see cref="User"/> is last in specified <see cref="AccountRole"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> to check.</param>
        /// <param name="role"><see cref="AccountRole"/> to check.</param>
        /// <returns>All groups where a <see cref="User"/> is last in specified <see cref="AccountRole"/>.</returns>
        public IQueryable<Group> GetGroupsWithLastInRoleForUser(User user, AccountRole role)
        {
            var accountsInRole = GetAccountsWithRoleForUser(user, role);
            var groups = accountsInRole
                .Select(g => g.Group)
                .Where(g => g.Accounts
                .Count(a => a.Role == role) == 1);
            return groups.AsQueryable<Group>();
        }

        /// <summary>
        /// Method for returning all accounts where a <see cref="User"/> is last in specified <see cref="AccountRole"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> to check.</param>
        /// <param name="role"><see cref="AccountRole"/> to check.</param>
        /// <returns>All groups where a <see cref="User"/> is last in specified <see cref="AccountRole"/>.</returns>
        public IQueryable<Group> GetGroupsWithLastInRoleForNationalUser(User user, AccountRole role)
        {
            var accountsInRole = GetAccountsWithRoleForUser(user, role);

            var groups = accountsInRole
                .Select(g => g.Group)
                .Where(g => g.Accounts
                .Count(a => a.Role == role && a.User.Country.Id == user.Country.Id) == 1);

            return groups.AsQueryable<Group>();
        }

        /// <summary>
        /// Method for checking if given <see cref="User"/> has <see cref="Account"/> that is the last one in a given
        /// <see cref="AccountRole"/> for a given <see cref="Group"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> to check.</param>
        /// <param name="role"><see cref="AccountRole"/> to check.</param>
        /// <param name="group"><see cref="Group"/> to check.</param>
        /// <returns>Boolean value as whether given <see cref="User"/> has <see cref="Account"/> that is the last one in a given
        /// <see cref="AccountRole"/> for a given <see cref="Group"/>.</returns>
        public bool IsUserLastInRoleForGivenGroup(User user, AccountRole role, Group group)
        {
            var groups = GetGroupsWithLastInRoleForUser(user, role);
            return (groups.Contains(group)) ? true : false;
        }

        /// <summary>
        /// Validate the provided new <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        /// <param name="accountToDelete">Account that is being deleted.</param>
        /// <param name="newHodAccount">The new Account that is to be a <see cref="AccountRole.HeadOfDelegation"/></param>
        /// <exception cref="ModelInvalidException">Thrown if the account is not in a state to be the new <see cref="AccountRole.HeadOfDelegation"/>.</exception>
        private void ValidateNewHod(Account accountToDelete, Account newHodAccount)
        {
            if (!IsAccountSuitableForNewHod(newHodAccount, accountToDelete.User.GetUserOwner(), accountToDelete.Group))
            {
                throw new ModelInvalidException("SelectedHod", "Selected Head of Delegation is not valid.");
            }
        }

        /// <summary>
        /// Delete an <see cref="Account"/>.
        /// </summary>
        /// <param name="account"><see cref="Account"/> to delete.</param>
        private void DeleteAccount(Account account)
        {
            // Get the user and group the account is assigned to before we delete the account, so we can notify
            // the user after deleting their account.
            var accountUser = account.User;
            var accountGroup = account.Group;

            // Delete the account and notify the user.
            // UnitOfWork.GetRepository<Account>().Delete(account.Id);
            // NotifyOwnerOfDelete(accountUser, accountGroup);
        }

        /// <summary>
        /// Returns a boolean value indicating whether a selected account is suitable for a new <see cref="AccountRole.HeadOfDelegation"/>
        /// role for a <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="account">Account to determine is suitable.</param>
        /// <param name="participatingEntity">Participating entity to determine whether the account is suitable for.</param>
        /// <returns>
        /// Boolean value as to whether the provided account is suitable for a new <see cref="AccountRole.HeadOfDelegation"/> role for
        /// the provided <see cref="DocumentOwner"/>.
        /// </returns>
        private bool IsAccountSuitableForNewHod(Account account, DocumentOwner participatingEntity, Group group)
        {
            return account.Role == AccountRole.User
                && account.Status == AccountStatus.Activated
                && account.Group.Id == group.Id
                && account.User.GetUserOwner().Id == participatingEntity.Id;
        }

        /// <summary>
        /// Notifies a <see cref="User"/> that their <see cref="Account"/> has been deleted.
        /// </summary>
        /// <param name="owner">The <see cref="User"/> the account belonged to.</param>
        /// <param name="group">The <see cref="Group"/> the account was for.</param>
        private void NotifyOwnerOfDelete(User owner, Group group)
        {
            var notificationMessage =
                $"You have been removed from the group: {group.Name}." +
                " Please contact a group manager if this has been done in error.";

            _notificationService.SendNotification(
                owner,
                group,
                Notification.Categories.Information,
                notificationMessage);
        }

        /// <summary>
        /// Notifies a <see cref="User"/> that their <see cref="Account"/> has been deleted.
        /// </summary>
        /// <param name="account">The <see cref="User"/> the account belongs to.</param>
        /// <param name="responsibleUser">The <see cref="User"/> that has enforced the role change.</param>
        /// <param name="role">Role that the user has been changed to.</param>
        private void NotifyUserOfAccountRoleChange(Account account, User responsibleUser, AccountRole role)
        {
            var notificationMessage =
                $"Your account role has been changed to {EnumHelper.GetValueDisplayName<AccountRole>(role)}" +
                $" by {responsibleUser.DisplayName} for group {account.Group.Name}.";

            _notificationService.SendNotification(
                account.User,
                account.Group,
                Notification.Categories.Information,
                notificationMessage);
        }

        /// <summary>
        /// Notifies a <see cref="User"/> that the HoD for a Nation has changed.
        /// </summary>
        /// <param name="account">The <see cref="User"/> the account belongs to.</param>
        /// <param name="outgoingHod">The <see cref="User"/> that is leaving the <see cref="Group"/>.</param>
        /// <param name="incomingHod">The <see cref="User"/> that is inheriting the Head of Delegation role.</param>
        private void NotifyUsersOfHodChange(Account account, User outgoingHod, User incomingHod)
        {
            var notificationMessage =
                $@"The {account.Group.Name} Head of Delegation for {outgoingHod.Nationality.Name}, {outgoingHod.DisplayName} ({outgoingHod.Email}) 
                has left the group. The new Head of Delegation is {incomingHod.DisplayName} ({incomingHod.Email}).";

            _notificationService.SendNotification(
                account.User,
                account.Group,
                Notification.Categories.Information,
                notificationMessage);
        }

        /// <summary>
        /// Method for returning all accounts belonging to a <see cref="User"/> with a specified <see cref="AccountRole"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> that the accounts belong to.</param>
        /// <param name="role">The <see cref="AccountRole"/> that the accounts have.</param>
        /// <returns>Collections of <see cref="Account"/>s that the user has with specified <see cref="AccountRole"/>.</returns>
        private IQueryable<Account> GetAccountsWithRoleForUser(User user, AccountRole role)
        {
            var accounts = user.Accounts
                .Where(a => a.Status == AccountStatus.Activated
                            && a.Role == role)
                .AsQueryable();
            return accounts;
        }
    }
}
