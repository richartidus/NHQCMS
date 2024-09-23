using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.UserService.Exceptions;

namespace Nato.Cms.Domain.Models.Extensions
{
    /// <summary>
    /// Extension methods for the <see cref="Group"/> class.
    /// </summary>
    public static class GroupExtensions
    {
        /// <summary>
        /// Gets a user's <see cref="Account"/> for the <see cref="Group"/>.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to check within.</param>
        /// <param name="user">The user to lookup.</param>
        /// <returns>The user's <see cref="Account"/> for the <see cref="Group"/>.</returns>
        /// <exception cref="GroupAccountNotFoundException">Thrown if the user does not have an <see cref="Account"/> for the <see cref="Group"/>.</exception>
        public static Account GetAccount(this Group group, User user)
        {
            var returnAccount = group.Accounts.FirstOrDefault(account => account.User.Id == user.Id);

            if (returnAccount == null)
            {
                throw new GroupAccountNotFoundException(
                    string.Format(
                        "Account for User ID: {0} | Group ID: {1} could not be found.",
                        user.Id,
                        group.Id));
            }

            return returnAccount;
        }

        /// <summary>
        /// Checks whether a user has an active <see cref="Account"/> for the <see cref="Group"/>.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to check within.</param>
        /// <param name="user">The user to lookup.</param>
        /// <returns>Whether the user has an active <see cref="Account"/> for the <see cref="Group"/>.</returns>
        public static bool IsActive(this Group group, User user)
        {
            return group.Accounts
                .Any(account =>
                    account.User.Id == user.Id
                    && account.Status == AccountStatus.Activated);
        }

        /// <summary>
        /// Checks whether a user has an active <see cref="Account"/> for the <see cref="Group"/> with the required <see cref="AccountRole"/>.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to check within.</param>
        /// <param name="user">The user to lookup.</param>
        /// <param name="role">The <see cref="AccountRole"/> to check for.</param>
        /// <returns>Whether the user has an active <see cref="Account"/> for the <see cref="Group"/> with the required <see cref="AccountRole"/>.</returns>
        public static bool IsActiveWithRole(this Group group, User user, AccountRole role)
        {
            return group.Accounts
                .Any(account =>
                    account.User.Id == user.Id
                    && account.Status == AccountStatus.Activated
                    && account.Role == role);
        }

        /// <summary>
        /// Gets the active <see cref="AccountRole.HeadOfDelegation"/>s for the <see cref="Group"/>.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to check within.</param>
        /// <param name="documentOwner">The <see cref="DocumentOwner"/> to lookup.</param>
        /// <returns>The active <see cref="AccountRole.HeadOfDelegation"/>s for the <see cref="Group"/>.</returns>
        public static IEnumerable<Account> GetActiveHeadOfDelegations(this Group group, DocumentOwner documentOwner)
        {
            /*
            var accounts = group.Accounts
                .Where(account =>
                    account.Status == AccountStatus.Activated
                    && account.Role == AccountRole.HeadOfDelegation
                    && account.User.GetUserOwner().Id == documentOwner.Id);
            */

            return group.Accounts
                .Where(account =>
                    account.Status == AccountStatus.Activated
                    && account.Role == AccountRole.HeadOfDelegation
                    && account.User.GetUserOwner().Id == documentOwner.Id);
        }

        /// <summary>
        /// Checks whether an active <see cref="AccountRole.HeadOfDelegation"/> exists for the <see cref="Group"/>.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to check within.</param>
        /// <param name="documentOwner">The <see cref="DocumentOwner"/> to lookup.</param>
        /// <returns>Whether an active <see cref="AccountRole.HeadOfDelegation"/> exists for the <see cref="Group"/></returns>
        public static bool HasActiveHeadOfDelegation(this Group group, DocumentOwner documentOwner)
        {
            return GetActiveHeadOfDelegations(group, documentOwner).Any();
        }

        /// <summary>
        /// Gets the active <see cref="AccountRole.GroupManager"/>s for the <see cref="Group"/>.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to check within.</param>
        /// <returns>The active <see cref="AccountRole.HeadOfDelegation"/>s for the <see cref="Group"/>.</returns>
        public static IEnumerable<Account> GetActiveGroupManagers(this Group group)
        {
            return group.Accounts
                .Where(account =>
                    account.Status == AccountStatus.Activated
                    && account.Role == AccountRole.GroupManager);
        }

        /// <summary>
        /// Checks whether an active <see cref="AccountRole.GroupManager"/> exists for the <see cref="Group"/>.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to check within.</param>
        /// <returns>Whether an active <see cref="AccountRole.GroupManager"/> exists for the <see cref="Group"/></returns>
        public static bool HasActiveGroupManager(this Group group)
        {
            return group.GetActiveGroupManagers().Any();
        }

        /// <summary>
        /// Gets the open meeting if one exists. If there is no open meeting, returns the latest closed meeting. If
        /// there are no open or closed meetings returns null.
        /// </summary>
        /// <param name="group">Group to get latest meeting for.</param>
        /// <returns>Latest meeting for the group.</returns>
        public static Meeting GetLatestOpenOrClosedMeeting(this Group group)
        {
            var latestMeeting = default(Meeting);

            if (group.HasCurrentMeeting)
            {
                latestMeeting = group.CurrentMeeting;
            }
            else
            {
                latestMeeting = group.Meetings
                    .Where(meeting => meeting.Status == MeetingStatus.Closed)
                    .OrderByDescending(meeting => meeting.Start)
                    .FirstOrDefault();
            }

            return latestMeeting;
        }

        /// <summary>
        /// Retrieves the previous <see cref="Meeting"/> entities for a <see cref="Group"/>.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to retrieve <see cref="Meeting"/> entities for.</param>
        /// <returns>The previous <see cref="Meeting"/> entities for a <see cref="Group"/>.</returns>
        public static IEnumerable<Meeting> GetPreviousMeetings(this Group group)
        {
            return group.Meetings.Where(meeting => meeting.Status == MeetingStatus.Closed);
        }
    }
}
