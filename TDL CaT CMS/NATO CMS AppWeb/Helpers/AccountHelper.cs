using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Domain.Services.UrlService;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Helper methods for working with accounts.
    /// </summary>
    public static class AccountHelper
    {
        /// <summary>
        /// Creates a new pending account for the passed user and stores it in the database.
        /// </summary>
        /// <param name="model">The model containing the Request Access form data.</param>
        /// <param name="requestingUser">The User requesting an account.</param>
        /// <returns>The pending account that is created for the user.</returns>
        public static Account CreateAndStorePendingAccount(RequestAccountViewModel model, User requestingUser, RepositoryFacade m_repositoryFacade, bool isSupportStaffRequest = false)
        {
            var requestedGroup = m_repositoryFacade.GroupRepository.Get(model.GroupId);
            var usersNationality = requestingUser.Nationality;

            var pendingStatus = GetPendingStatus(requestedGroup, usersNationality, m_repositoryFacade.AccountRepository, isSupportStaffRequest);

            var pendingAccount = new Account
            {
                User = requestingUser,
                Group = requestedGroup,
                Status = pendingStatus,
                Role = model.UserType
            };

            m_repositoryFacade.AccountRepository.Save(pendingAccount);

            return pendingAccount;
        }

        /// <summary>
        /// Sends notifications to users who can approve the passed pending account.
        /// </summary>
        /// <param name="pendingAccount">The pending account that needs to be approved.</param>
        public static void NotifyApprovalUsers(Account pendingAccount, IMembershipService membershipService, IProfileService profileService, IUrlService urlService, IMailHandler mailHandler, RepositoryFacade repositoryFacade, bool isSupportStaff = false)
        {
            var usersToNotify = new List<SystemUser>();

            if (isSupportStaff)
            {
                usersToNotify = GetGroupSupportStaffs(pendingAccount.Group, membershipService, profileService, repositoryFacade);
            }
            else if (pendingAccount.Status == Account.AccountStatus.AwaitingHoDApproval)
            {
                usersToNotify = GetGroupNationHoDs(pendingAccount.Group, pendingAccount.User.Nationality, membershipService, profileService, repositoryFacade);
            }
            else
            {
                usersToNotify = GetGroupManagers(pendingAccount.Group, membershipService, profileService, repositoryFacade);
            }

            foreach (var userToNotify in usersToNotify)
            {
                if (isSupportStaff)
                {
                    NotificationService.CreateNotification(repositoryFacade.NotificationRepository, mailHandler, urlService,
                    userToNotify.CmsUser, Notification.Categories.Action,
                    String.Format("A new access request to your support staff group has been submitted by {0} {1}.",
                        pendingAccount.User.FirstName, pendingAccount.User.LastName),
                    "User", "Pending");
                }
                else
                {
                    NotificationService.CreateNotification(repositoryFacade.NotificationRepository, mailHandler, urlService,
                    userToNotify.CmsUser, Notification.Categories.Action,
                    String.Format("A new access request for the group {0} has been submitted by {1} {2}.",
                        pendingAccount.Group.Name, pendingAccount.User.FirstName, pendingAccount.User.LastName),
                    "User", "Pending");
                }
            }
        }

        /// <summary>
        /// Gets the managers for the passed group.
        /// </summary>
        /// <param name="group">The group to get managers for.</param>
        /// <returns>List of SystemUsers for group managers.</returns>
        private static List<SystemUser> GetGroupManagers(Group group, IMembershipService membershipService, IProfileService profileService, RepositoryFacade repositoryFacade)
        {
            var groupManagerAccounts = repositoryFacade.AccountRepository.Get().Where(account =>
                account.Role == Account.Roles.Manager
                && Equals(account.Group, group)
                && account.Status == Account.AccountStatus.Activated);

            var managerList = ConvertAccountEnumToSystemUserList(groupManagerAccounts, membershipService, profileService, repositoryFacade);
            return managerList;
        }

        /// <summary>
        /// Gets the Heads of Delegations for the passed nation within the passed group.
        /// </summary>
        /// <param name="group">The group the nation belongs to.</param>
        /// <param name="nation">The nation the HoDs belong to.</param>
        /// <returns>SystemUser containing the HoD accounts or null if HoD is not found.</returns>
        private static List<SystemUser> GetGroupNationHoDs(Group group, Nation nation, IMembershipService membershipService, IProfileService profileService, RepositoryFacade repositoryFacade)
        {
            var accountsOfHoD = repositoryFacade.AccountRepository.Get().Where(account =>
                account.Role == Account.Roles.HeadOfDelegation
                && Equals(account.Group, group)
                && Equals(account.User.Nationality, nation)
                && account.Status == Account.AccountStatus.Activated);

            var listOfHoDs = ConvertAccountEnumToSystemUserList(accountsOfHoD, membershipService, profileService, repositoryFacade);
            return listOfHoDs;
        }

        /// <summary>
        /// Gets the support staff members for the passed group.
        /// </summary>
        /// <param name="group">The group the support staff belongs to.</param>
        /// <returns>SystemUser containing the Support Staff accounts or null if Support Staff accounts are not found.</returns>
        private static List<SystemUser> GetGroupSupportStaffs(Group group, IMembershipService membershipService, IProfileService profileService, RepositoryFacade repositoryFacade)
        {
            if (group.SupportStaffId == null)
            {
                throw new Exception("Group does not have a support staff group assigned to it.");
            }

            var accountsToNotify = repositoryFacade.AccountRepository.Get()
                .Where(account =>
                    account.Status == Account.AccountStatus.Activated
                    && account.User.AssociatedBody != null
                    && account.User.AssociatedBody.Id == group.SupportStaffId)
                .Select(account => account.User)
                .Distinct();

            if (!accountsToNotify.Any())
            {
                accountsToNotify = repositoryFacade.AccountRepository.Get()
                    .Where(account =>
                        account.Status == Account.AccountStatus.Activated
                        && account.User.SuperUser)
                    .Select(account => account.User)
                    .Distinct();
            }

            var listOfSupportStaffs = ConvertUserEnumToSystemUserList(accountsToNotify, membershipService, profileService, repositoryFacade);
            return listOfSupportStaffs;
        }

        /// <summary>
        /// Gets the initial status for the requesting users new account.
        /// </summary>
        /// <param name="group">The group the user is requesting access to.</param>
        /// <param name="nation">The users nationality.</param>
        /// <returns>The users initial account status.</returns>
        private static Account.AccountStatus GetPendingStatus(Group group, Nation nation, IAccountRepository accountRepository, bool isSupportStaffRequest = false)
        {
            var pendingStatus = default(Account.AccountStatus);

            if (isSupportStaffRequest)
            {
                pendingStatus = Account.AccountStatus.AwaitingSupportStaffActivation;
            }
            else if (CheckGroupForNationHoD(group, nation, accountRepository))
            {
                pendingStatus = Account.AccountStatus.AwaitingHoDApproval;
            }
            else
            {
                pendingStatus = Account.AccountStatus.AwaitingManagerActivation;
            }

            return pendingStatus;
        }

        /// <summary>
        /// Checks to see if the passed nation has a HoD in the passed group.
        /// </summary>
        /// <param name="group">The group to look for a HoD in.</param>
        /// <param name="nation">The nation to look for a HoD in.</param>
        /// <returns>True if there is a HoD for the nation in the group, false otherwise.</returns>
        private static bool CheckGroupForNationHoD(Group group, Nation nation, IAccountRepository accountRepository)
        {
            var nationHasHodInGroup = accountRepository.Get().Where(account =>
                account.Role == Account.Roles.HeadOfDelegation
                && Equals(account.Group, group)
                && Equals(account.User.Nationality, nation)
                && account.Status == Account.AccountStatus.Activated).Any();

            return nationHasHodInGroup;
        }

        /// <summary>
        /// Converts an IEnumerable of Account to a List of SystemUser.
        /// </summary>
        /// <param name="accounts">The accounts to convert.</param>
        /// <returns>List of SystemUser accounts.</returns>
        private static List<SystemUser> ConvertAccountEnumToSystemUserList(
            IEnumerable<Account> accounts, IMembershipService membershipService, IProfileService profileService, RepositoryFacade repositoryFacade)
        {
            var userList = new List<SystemUser>();

            foreach (var account in accounts)
            {
                var systemUser = SystemUser.GetByUser(
                    account.User, membershipService, profileService, repositoryFacade.UserRepository, repositoryFacade.AccountRepository);
                userList.Add(systemUser);
            }

            return userList;
        }

        /// <summary>
        /// Converts an IEnumerable of User to a List of SystemUser.
        /// </summary>
        /// <param name="users">The users to convert.</param>
        /// <returns>List of SystemUser accounts.</returns>
        private static List<SystemUser> ConvertUserEnumToSystemUserList(
            IEnumerable<User> users, IMembershipService membershipService, IProfileService profileService, RepositoryFacade repositoryFacade)
        {
            var userList = new List<SystemUser>();

            foreach (var user in users)
            {
                var systemUser = SystemUser.GetByUser(
                    user, membershipService, profileService, repositoryFacade.UserRepository, repositoryFacade.AccountRepository);
                userList.Add(systemUser);
            }

            return userList;
        }
    }
}