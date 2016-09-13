using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for working with <see cref="Account"/> entities.
    /// </summary>
    public class AccountService : BaseDbEntityService<Account>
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
        /// Deletes an <see cref="Account"/> from the repository.
        /// </summary>
        /// <param name="account"><see cref="Account"/> to delete.</param>
        public void Delete(Account account)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            using (var transaction = UnitOfWork.GetRepository<Account>().BeginTransaction())
            {
                try
                {
                    // Get the user and group the account is assigned to before we delete the account, so we can notify
                    // the user after deleting their account.
                    var accountUser = account.User;
                    var accountGroup = account.Group;

                    // Delete the account and notify the user.
                    UnitOfWork.GetRepository<Account>().Delete(account.Id);
                    NotifyOwnerOfDelete(accountUser, accountGroup);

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
            var activeHods = account.Group.GetActiveHeadOfDelegations(account.User.GetParticipatingEntity());
            return activeHods.Count() == 1 && activeHods.SingleOrDefault(hodAccount => hodAccount.Id == account.Id) != null;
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
    }
}
