using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Security;
using Nato.Cms.App.Web.Users.AspNet;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.UserService.AspNet;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using SpUser = Microsoft.SharePoint.Client.User;

namespace Nato.Cms.Domain.Services.UserService
{
    /// <summary>
    /// Represents a user account within both SharePoint/Extranet and the CMS.
    /// </summary>
    public class SystemUser
    {
        /// <summary>
        /// The users CMS account (used internally by this app; Primarily used for holding information that cannot be stored in ASP.NET).
        /// </summary>
        private readonly User m_cmsUser;

        /// <summary>
        /// Service to use when working with ASP.NET membership users.
        /// </summary>
        private readonly IMembershipService m_membershipService;

        /// <summary>
        /// The users ASP.NET profile (used by SharePoint/Extranet; Primarily used for storing user information).
        /// </summary>
        private readonly IUserProfile m_profile;

        /// <summary>
        /// Repository to work with user data.
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// The users ASP.NET membership account (used by SharePoint/Extranet; Primarily used for authentication).
        /// </summary>
        private MembershipUser m_membershipUser;

        /// <summary>
        /// Creates a new SystemUser object
        /// </summary>
        /// <param name="membershipUser">The ASP.NET membership account to use for the user.</param>
        /// <param name="profile">The ASP.NET profile to use for the user.</param>
        /// <param name="cmsUser">The internal CMS account to use for the user.</param>
        /// <param name="unitOfWork">The unit of work to use for database operations.</param>
        public SystemUser(
            MembershipUser membershipUser,
            IUserProfile profile,
            User cmsUser,
            UnitOfWork unitOfWork,
            IMembershipService membershipService)
        {
            m_membershipUser = membershipUser;
            m_profile = profile;
            m_cmsUser = cmsUser;
            m_unitOfWork = unitOfWork;
            m_membershipService = membershipService;

            if (MultipleProfilesCheck() && !CheckProfilesInSync())
            {
                SyncProfiles();
            }
        }

        /// <summary>
        /// The users CMS entity.
        /// Should only be directly accessed when storing in the member variable of a database entity.
        /// </summary>
        public User CmsUser
        {
            get { return m_cmsUser; }
        }

        /// <summary>
        /// Checks to see if this user has multiple profiles (e.g. a CMS and ASP.NET profile).
        /// </summary>
        /// <returns>True if user has multiple profiles, false otherwise.</returns>
        private bool MultipleProfilesCheck()
        {
            var multipleProfiles = m_cmsUser != null && m_profile != null;
            return multipleProfiles;
        }

        /// <summary>
        /// Saves and commits any changes made to the ASP.NET Profile and CMS model.
        /// </summary>
        public void SaveChanges()
        {
            if (CmsUser != null)
            {
                m_unitOfWork.GetRepository<User>().Save(m_cmsUser);
            }

            if (m_membershipUser != null)
            {
                m_membershipService.UpdateUser(m_membershipUser);
            }

            if (m_profile != null)
            {
                m_profile.Save();
            }
        }

        /// <summary>
        /// Checks to see if profile data is in sync or not.
        /// </summary>
        private bool CheckProfilesInSync()
        {
            var areSynced = true;

            foreach (var keys in GetPropertyKeys())
            {
                var cmsValue = GetPropertyValue(m_cmsUser, keys.CmsKey);
                var profileValue = GetPropertyValue(m_profile, keys.ProfileKey);

                if (!string.Equals(cmsValue, profileValue))
                {
                    areSynced = false;
                }
            }

            return areSynced;
        }

        /// <summary>
        /// Gets a enumerable of accounts where the user has the passed status.
        /// </summary>
        /// <param name="status">The status to find.</param>
        /// <returns>Enumerable of accounts where this user has the passed status.</returns>
        private IEnumerable<Account> GetAccountsWithStatus(Account.AccountStatus status)
        {
            var accountResults = m_unitOfWork.GetRepository<Account>().Get().Where(
                account =>
                    Equals(account.User, m_cmsUser)
                    && account.Status == status);

            return accountResults;
        }

        /// <summary>
        /// Sets all accounts for the user with the status AwaitingUserCreation to Activated.
        /// </summary>
        private void ActivateAccountsAwaitingUserCreation()
        {
            var accountsToBeActivated = GetAccountsWithStatus(Account.AccountStatus.AwaitingUserCreation);
            foreach (var account in accountsToBeActivated)
            {
                account.Status = Account.AccountStatus.Activated;
                m_unitOfWork.GetRepository<Account>().Save(account);
            }
        }

        /// <summary>
        /// Gets a enumerable of groups where the user has an active account and the passed role.
        /// </summary>
        /// <param name="role">The role to find.</param>
        /// <returns>Enumerable of groups where this user has the passed role.</returns>
        public IEnumerable<Group> GetGroupsWithRole(Role role)
        {
            var groupResults = m_unitOfWork.GetRepository<Account>().Get().Where(
                account =>
                    Equals(account.User, m_cmsUser)
                    && account.Role == role
                    && account.Status == Account.AccountStatus.Activated)
                .Select(account => account.Group);

            return groupResults;
        }

        /// <summary>
        /// Checks to see if the user has the passed role in the passed group.
        /// </summary>
        /// <param name="role">The role to check for.</param>
        /// <param name="group">The group to get the users role from.</param>
        /// <returns>True if the user has the role in the group, false otherwise.</returns>
        public bool UserHasRoleInGroup(Role role, Group group)
        {
            var groupAccount = m_unitOfWork.GetRepository<Account>().Get().Where(
                account =>
                    Equals(account.User, m_cmsUser)
                    && Equals(account.Group, group)
                    && account.Status == Account.AccountStatus.Activated)
                .Select(account => account.Role).FirstOrDefault();

            return groupAccount == role;
        }

        /// <summary>
        /// Checks to see if the user has an activated account in the passed group.
        /// </summary>
        /// <param name="group">The group to check for an account.</param>
        /// <returns>True if the user is in the group with an active account, false otherwise.</returns>
        public bool IsActiveInGroup(Group group)
        {
            var groupAccount = m_unitOfWork.GetRepository<Account>().Get().FirstOrDefault(
                account =>
                    account.User.Id == m_cmsUser.Id
                    && account.Group.Id == group.Id
                    && account.Status == Account.AccountStatus.Activated);

            return groupAccount != null;
        }

        /// <summary>
        /// Checks to see if the user has an activated account with the passed role in the passed group.
        /// </summary>
        /// <param name="group">The group to check for an account.</param>
        /// <param name="role">The role the user needs to have.</param>
        /// <returns>True if the user is in the group with an active account and the specified role, false otherwise.</returns>
        public bool IsActiveInGroupWithRole(Group group, Role role)
        {
            var groupAccount = m_unitOfWork.GetRepository<Account>().Get().FirstOrDefault(
                account =>
                    Equals(account.User, m_cmsUser)
                    && Equals(account.Group, @group)
                    && Equals(account.Role, role)
                    && account.Status == Account.AccountStatus.Activated);

            return groupAccount != null;
        }

        /// <summary>
        /// Gets all groups the user has an activated account in.
        /// </summary>
        /// <returns>IEnumerable of Groups which the user belongs to and has an activated account.</returns>
        public IEnumerable<Group> GetActiveGroups()
        {
            var groupResults = m_unitOfWork.GetRepository<Account>().Get().Where(
                account =>
                    Equals(account.User, m_cmsUser)
                    && account.Status == Account.AccountStatus.Activated);

            var bleh = groupResults.Select(account => account.Group);

            return bleh;
        }

        /// <summary>
        /// Creates an ASP.NET MembershipUser using the existing CMS user model. If MembershipUser already exists does nothing.
        /// Creation token is also cleared and any accounts awaiting user creation are changed to Activated.
        /// </summary>
        public void CreateMembershipUser(
            string password,
            IMembershipService membershipService,
            IProfileService profileService)
        {
            if (m_membershipUser == null)
            {
                m_membershipUser = MembershipUserHelper.CreateUser(
                    m_cmsUser,
                    password,
                    m_unitOfWork.GetRepository<User>(),
                    membershipService,
                    profileService);
            }

            ClearCreationToken();
            ActivateAccountsAwaitingUserCreation();
        }

        /// <summary>
        /// Gets the users role within the passed group.
        /// </summary>
        /// <param name="group">The group to get the role from.</param>
        /// <returns>Users role in group. Throws exception if the user is not in the group.</returns>
        public Role GetRoleInGroup(Group group)
        {
            var groupAccount = m_unitOfWork.GetRepository<Account>().Get()
                .FirstOrDefault(
                    account => Equals(account.User, m_cmsUser)
                               && account.Status == Account.AccountStatus.Activated
                               && Equals(account.Group, @group));

            if (groupAccount == null)
            {
                throw new GroupAccountNotFoundException(
                    string.Format("Unable to get users role in group {0}; account does not exist.", group.Name));
            }

            return groupAccount.Role;
        }

        /// <summary>
        /// Gets the users account for the passed group.
        /// </summary>
        /// <param name="group">The group to get the users account for.</param>
        /// <returns>The users account for the passed group.</returns>
        /// <exception cref="GroupAccountNotFoundException">Throw if the user does not have an account for the requested group.</exception>
        public Account GetAccountForGroup(Group group)
        {
            try
            {
                return m_unitOfWork.GetRepository<Account>().Get(CmsUser, group);
            }
            catch (EntityNotFoundException)
            {
                throw new GroupAccountNotFoundException(
                    string.Format(
                        "User ID '{0}' does not have an account for the group '{1}'.",
                        CmsUser.Id,
                        group.Name));
            }
        }

        /// <summary>
        /// Removes the users creation token so an account can no longer be created using it and saves user changes.
        /// </summary>
        private void ClearCreationToken()
        {
            CreationToken = null;
            SaveChanges();
        }

        /// <summary>
        /// Sync the ASP.NET Profile and the CMS model to have the same data. The CMS data takes priority unless it is null.
        /// </summary>
        private void SyncProfiles()
        {
            foreach (var keys in GetPropertyKeys())
            {
                SyncProperty(keys.CmsKey, keys.ProfileKey);
            }

            SaveChanges();
        }

        /// <summary>
        /// Syncs the passed properties. The CMS data takes priority unless it is null.
        /// </summary>
        /// <param name="propertyCmsName">The name of the property within the CMS database.</param>
        /// <param name="propertyProfileName">The name of the property within ASP.NET profile.</param>
        private void SyncProperty(string propertyCmsName, string propertyProfileName)
        {
            var cmsValue = GetPropertyValue(m_cmsUser, propertyCmsName);
            var profileValue = GetPropertyValue(m_profile, propertyProfileName);

            var valueToSync = string.IsNullOrEmpty((string)cmsValue) ? profileValue : cmsValue;

            SetPropertyValue(m_cmsUser, propertyCmsName, valueToSync);
            SetPropertyValue(m_profile, propertyProfileName, valueToSync);
        }

        /// <summary>
        /// Sets the value of the passed property on the passed object.
        /// </summary>
        /// <param name="obj">The object to set the property on.</param>
        /// <param name="propertyName">The property to set on the object.</param>
        /// <param name="value">The value to assign to the property.</param>
        private static void SetPropertyValue(object obj, string propertyName, object value)
        {
            obj.GetType().GetProperty(propertyName).SetValue(obj, value);
        }

        /// <summary>
        /// Gets the value of the passed property from the passed object.
        /// </summary>
        /// <param name="obj">The object to get the property from.</param>
        /// <param name="propertyName">The property to get from the object.</param>
        /// <returns>Object containing the properties value.</returns>
        private static object GetPropertyValue(object obj, string propertyName)
        {
            return obj.GetType().GetProperty(propertyName).GetValue(obj);
        }

        /// <summary>
        /// Gets a SystemUser object using a CMS User domain object.
        /// </summary>
        /// <param name="user">The user to get the SystemUser for.</param>
        /// <param name="membershipService">The service to use for working with ASP.NET membership data.</param>
        /// <param name="profileService">The service to use for working with ASP.NET profile data.</param>
        /// <param name="unitOfWork">The unit of work to use for database operations.</param>
        /// <returns>SystemUser for the user if found, null otherwise.</returns>
        public static SystemUser GetByUser(
            User user,
            IMembershipService membershipService,
            IProfileService profileService,
            UnitOfWork unitOfWork)
        {
            var membershipUser = default(MembershipUser);
            if (user.AspNetMembershipId != null)
            {
                membershipUser = membershipService.GetUser(user.AspNetMembershipId);
            }

            UserProfile profile = null;
            if (membershipUser != null)
            {
                profile = profileService.GetUserProfile(membershipUser.UserName);
            }

            var systemUser = new SystemUser(membershipUser, profile, user, unitOfWork, membershipService);
            return systemUser;
        }

        /// <summary>
        /// Gets a SystemUser object via a creation token.
        /// </summary>
        /// <param name="creationToken">The creation token of the user to find.</param>
        /// <param name="membershipService">The service to use for working with ASP.NET membership data.</param>
        /// <param name="profileService">The service to use for working with ASP.NET profile data.</param>
        /// <param name="unitOfWork">The unit of work to use for database operations.</param>
        /// <returns>SystemUser for the user if the creation token exists, null otherwise.</returns>
        public static SystemUser GetByCreationToken(
            string creationToken,
            IMembershipService membershipService,
            IProfileService profileService,
            UnitOfWork unitOfWork)
        {
            var cmsUser =
                unitOfWork.GetRepository<User>().Get().FirstOrDefault(user => user.CreationToken == creationToken);

            return cmsUser == null ? null : GetByUser(cmsUser, membershipService, profileService, unitOfWork);
        }

        /// <summary>
        /// Gets a SystemUser object for the currently logged in ASP.NET Membership user.
        /// </summary>
        /// <param name="membershipService">The service to use for accessing ASP.NET membership data.</param>
        /// <param name="profileService">The service to use for accessing ASP.NET profile data.</param>
        /// <param name="unitOfWork">The unit of work to use for database operations.</param>
        /// <returns>SystemUser for the currently logged in user.</returns>
        public static SystemUser GetCurrentUser(
            IMembershipService membershipService,
            IProfileService profileService,
            UnitOfWork unitOfWork)
        {
            var currentMembershipUser = GetCurrentMembershipUser(membershipService);
            var currentProfile = GetProfileForMembershipUser(profileService, currentMembershipUser);

            var currentCmsUser = GetCmsUserByMembershipUser(unitOfWork.GetRepository<User>(), currentMembershipUser);
            if (currentCmsUser == null)
            {
                throw new NullReferenceException(
                    "User is logged in to ASP.NET membership but could not be found within the CMS database.");
            }

            var currentUser = new SystemUser(
                currentMembershipUser,
                currentProfile,
                currentCmsUser,
                unitOfWork,
                membershipService);
            return currentUser;
        }

        /// <summary>
        /// Gets a SystemUser by using the ID of the user within the CMS database.
        /// </summary>
        /// <param name="id">The database ID of the users CMS account.</param>
        /// <param name="membershipService">The service to use for working with ASP.NET membership data.</param>
        /// <param name="profileService">The service to use for working with ASP.NET profile data.</param>
        /// <param name="unitOfWork">The unit of work to use for database operations.</param>
        /// <returns>SystemUser for the passed CMS user id.</returns>
        public static SystemUser GetUserByCmsId(
            int id,
            IMembershipService membershipService,
            IProfileService profileService,
            UnitOfWork unitOfWork)
        {
            var user = unitOfWork.GetRepository<User>().Get(id);
            if (user == null)
            {
                throw new EntityNotFoundException("User ID was not found.");
            }

            return GetByUser(user, membershipService, profileService, unitOfWork);
        }

        /// <summary>
        /// Gets a SystemUser from a SharePoint CSOM User object.
        /// </summary>
        /// <param name="sharePointUser">The SharePoint user to get the SystemUser for.</param>
        /// <param name="membershipService">The service to use for working with ASP.NET membership data.</param>
        /// <param name="profileService">The service to use for working with ASP.NET profile data.</param>
        /// <param name="unitOfWork">The unit of work to use for database operations.</param>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <returns>SystemUser for the passed SharePoint user.</returns>
        /// <exception cref="EntityNotFoundException">Thrown if user does not exist in the CMS database.</exception>
        public static SystemUser GetUserBySharePointUser(
            SpUser sharePointUser,
            IMembershipService membershipService,
            IProfileService profileService,
            UnitOfWork unitOfWork,
            ILogger logger)
        {
            logger.Trace("Getting SystemUser for SharePoint/Extranet user: " + sharePointUser.UserId.NameId);
            var membershipUser = membershipService.GetUser(sharePointUser.UserId.NameId);
            var cmsUser = unitOfWork.GetRepository<User>().Get(
                user =>
                    user.AspNetMembershipId == (Guid)membershipUser.ProviderUserKey)
                .First();

            return GetByUser(cmsUser, membershipService, profileService, unitOfWork);
        }

        /// <summary>
        /// Gets the CMS User domain object for the passed MembershipUser.
        /// </summary>
        /// <param name="userRepository">The repository to use for accessing CMS User data.</param>
        /// <param name="membershipUser">The MembershipUser of the User to get.</param>
        /// <returns>User object for the passed MembershipUser or null if the user does not exist in the CMS.</returns>
        private static User GetCmsUserByMembershipUser(IRepository<User> userRepository, MembershipUser membershipUser)
        {
            var providerKey = GetProviderUserKeyAsGuid(membershipUser);
            var cmsUser = userRepository.Get(user => user.AspNetMembershipId == providerKey).FirstOrDefault();

            return cmsUser;
        }

        /// <summary>
        /// Gets the ProviderUserKey property from a MembershipUser as a Guid.
        /// </summary>
        /// <param name="membershipUser">The MembeshipUser to get the key from.</param>
        /// <returns>The key as a Guid object.</returns>
        private static Guid GetProviderUserKeyAsGuid(MembershipUser membershipUser)
        {
            var providerKey = Convert.ToString(membershipUser.ProviderUserKey);
            var guid = new Guid(providerKey);

            return guid;
        }

        /// <summary>
        /// Gets the ASP.NET Profile for the passed MembershipUser.
        /// </summary>
        /// <param name="profileService">Service to use for accessing profile data.</param>
        /// <param name="membershipUser">The MembershipUser to get the profile of.</param>
        /// <returns>UserProfile for the passed user.</returns>
        private static UserProfile GetProfileForMembershipUser(
            IProfileService profileService,
            MembershipUser membershipUser)
        {
            var profile = profileService.GetUserProfile(membershipUser.UserName);

            return profile;
        }

        /// <summary>
        /// Gets the currently logged in ASP.NET membership user account.
        /// </summary>
        /// <returns>MembershipUser for the currently logged in user.</returns>
        private static MembershipUser GetCurrentMembershipUser(IMembershipService membershipService)
        {
            var currentUser = membershipService.GetUser();

            if (currentUser == null)
            {
                throw new UserNotLoggedInException("Cannot get the current user when no user is logged in.");
            }

            return currentUser;
        }

        /// <summary>
        /// Gets an object containing the property names of each properties in the different profiles.
        /// </summary>
        /// <returns>Object of objects containing CMS key and Profile key of each property.</returns>
        private static dynamic GetPropertyKeys()
        {
            var propertyKeys = new[]
            {
                new { CmsKey = "FirstName", ProfileKey = "FirstName" },
                new { CmsKey = "LastName", ProfileKey = "LastName" },
                new { CmsKey = "Organisation", ProfileKey = "CompanyName" },
                new { CmsKey = "Position", ProfileKey = "JobTitle" },
                new { CmsKey = "Phone", ProfileKey = "PhoneNumber" }
            };

            return propertyKeys;
        }

        public bool CanStartCollaborationOnDocument(Document document)
        {
            var canCollaborate = false;

            if (document is CapabilityTeamDocument)
            {
                canCollaborate = IsActiveInGroup(document.SubmittedTo()) &&
                                 ParticipatingEntity.Equals(document.Originator);
            }
            else if (document is ImsDocument)
            {
                var documentAsIms = (ImsDocument)document;
                canCollaborate = documentAsIms.OriginatingUser.Id == m_cmsUser.Id;
            }
            else
            {
                throw new NotImplementedException(
                    string.Format("Cannot check collaboration permissions on document type {0}.", document.GetType()));
            }

            return canCollaborate;
        }

        /// <summary>
        /// Changes the password for the underlying ASP.NET membership user.
        /// </summary>
        /// <param name="oldPassword">The users current password.</param>
        /// <param name="newPassword">The users new password.</param>
        /// <exception cref="MembershipPasswordException">
        /// Thrown when the password could not be updated.
        /// Can be caused by an invalid current password or new password or an ASP.NET error.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the passed passwords does not meet the necessary requirements.
        /// </exception>
        public void ChangePassword(string oldPassword, string newPassword)
        {
            try
            {
                if (!m_membershipUser.ChangePassword(oldPassword, newPassword))
                {
                    throw new MembershipPasswordException("ASP.NET membership was unable to change the password.");
                }
            }
            catch (ArgumentException exception)
            {
                // Appears to be thrown on password requirements not being met.
                throw new PasswordRequirementException(exception.Message);
            }
        }

        /// <summary>
        /// Reset a users password to a new one provided.
        /// </summary>
        /// <param name="newPassword">The new password to use.</param>
        /// <exception cref="MembershipPasswordException">If the password reset fails.</exception>
        public void ResetPassword(string newPassword)
        {
            if (m_membershipUser != null)
            {
                if (!m_membershipUser.ChangePassword(m_membershipUser.ResetPassword(), newPassword))
                {
                    throw new MembershipPasswordException("ASP.NET membership was unable to change the password.");
                }
            }
        }

        #region UserProperties

        /// <summary>
        /// The users login user name.
        /// </summary>
        public string UserName
        {
            get { return m_membershipUser.UserName; }
        }

        /// <summary>
        /// The last name of the user.
        /// </summary>
        public string LastName
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.LastName;
                }
                else
                {
                    return m_profile.LastName;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.LastName = value;
                }

                if (m_profile != null)
                {
                    m_profile.LastName = value;
                }
            }
        }

        /// <summary>
        /// The first name of the user.
        /// </summary>
        public string FirstName
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.FirstName;
                }
                else
                {
                    return m_profile.FirstName;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.FirstName = value;
                }

                if (m_profile != null)
                {
                    m_profile.FirstName = value;
                }
            }
        }

        /// <summary>
        /// The users full name.
        /// </summary>
        public string FullName
        {
            get { return string.Format("{0} {1}", FirstName, LastName); }
        }

        /// <summary>
        /// The status the user belongs to.
        /// </summary>
        public User.Statuses Status
        {
            get { return m_cmsUser.Status; }
            set { m_cmsUser.Status = value; }
        }

        /// <summary>
        /// The sub status the user has within their main status (e.g. Military or Civilian).
        /// </summary>
        public User.SubStatuses? SubStatus
        {
            get { return m_cmsUser.SubStatus; }
            set { m_cmsUser.SubStatus = value; }
        }

        /// <summary>
        /// The organisation the user belongs to.
        /// </summary>
        public string Organisation
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.Organisation;
                }
                else
                {
                    return m_profile.CompanyName;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.Organisation = value;
                }

                if (m_profile != null)
                {
                    m_profile.CompanyName = value;
                }
            }
        }

        /// <summary>
        /// The users position within their company.
        /// </summary>
        public string Position
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.Position;
                }
                else
                {
                    return m_profile.JobTitle;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.Position = value;
                }

                if (m_profile != null)
                {
                    m_profile.JobTitle = value;
                }
            }
        }

        /// <summary>
        /// The email address of the user.
        /// </summary>
        public string Email
        {
            get
            {
                if (m_cmsUser == null)
                {
                    return m_membershipUser.Email;
                }

                return m_cmsUser.Email;
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.Email = value;
                }

                if (m_profile != null)
                {
                    m_membershipUser.Email = value;
                }
            }
        }

        /// <summary>
        /// The additional email address of the user.
        /// </summary>
        public string AdditionalEmail
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.AdditionalEmail;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.AdditionalEmail = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// The users phone number in international format.
        /// </summary>
        public string Phone
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.Phone;
                }
                else
                {
                    return m_profile.PhoneNumber;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.Phone = value;
                }

                if (m_profile != null)
                {
                    m_profile.PhoneNumber = value;
                }
            }
        }

        /// <summary>
        /// The users NSN/DSN number.
        /// </summary>
        public string NsnDsn
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.NsnDsn;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.NsnDsn = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// The users fax number, in international format.
        /// </summary>
        public string Fax
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.Fax;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.Fax = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// The 1st line of the users address.
        /// </summary>
        public string AddressLine1
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.AddressLine1;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.AddressLine1 = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// The 2nd line of the users address.
        /// </summary>
        public string AddressLine2
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.AddressLine2;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.AddressLine2 = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// The 3rd line of the users address.
        /// </summary>
        public string AddressLine3
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.AddressLine3;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.AddressLine3 = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// Gets or sets the Military Service for the system user.
        /// </summary>
        public MilitaryService MilitaryService
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.MilitaryService;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.MilitaryService = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// The city the user lives in.
        /// </summary>
        public string City
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.City;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.City = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// The state of the users address.
        /// </summary>
        public string State
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.State;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.State = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// The zip code of the users address.
        /// </summary>
        public string ZipCode
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.ZipCode;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.ZipCode = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// The users country for their address.
        /// </summary>
        public Nation Country
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.Country;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.Country = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// Whether the user has Super User privileges or not.
        /// </summary>
        public bool SuperUser
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.SuperUser;
                }
                else
                {
                    return false;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.SuperUser = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// Token used when creating a user account.
        /// </summary>
        public string CreationToken
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.CreationToken;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.CreationToken = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// The NATO rank (or title) the user has.
        /// </summary>
        public NatoRankTitle NatoRankTitle
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.NatoRankTitle;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.NatoRankTitle = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// The nationality of the user.
        /// </summary>
        public Nation Nationality
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.Nationality;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.Nationality = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// The body the user is associated with.
        /// </summary>
        public DocumentOwner AssociatedBody
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.AssociatedBody;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                if (m_cmsUser != null)
                {
                    m_cmsUser.AssociatedBody = value;
                }
                else
                {
                    throw new NullReferenceException("Cannot set property; CMS user is required.");
                }
            }
        }

        /// <summary>
        /// Gets the users participating entity (null if no CMS user, associated body if they have one, nation otherwise).
        /// </summary>
        public DocumentOwner ParticipatingEntity
        {
            get
            {
                if (m_cmsUser != null)
                {
                    return m_cmsUser.GetParticipatingEntity();
                }
                else
                {
                    return null;
                }
            }
        }

        #endregion
    }
}
