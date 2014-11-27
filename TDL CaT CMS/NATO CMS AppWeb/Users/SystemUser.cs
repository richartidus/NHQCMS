using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.Security;
using System.Web.WebPages.Scope;
using Microsoft.SharePoint.Client.Sharing;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users.AspNet;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using User = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.App.Web.Users
{
    /// <summary>
    /// Exception thrown if a request is made that requiers a user to be logged in to ASP.NET membership.
    /// </summary>
    [Serializable]
    public class UserNotLoggedInException : Exception
    {
        public UserNotLoggedInException(string message)
            : base(message)
        {
        }

        protected UserNotLoggedInException(
            SerializationInfo info,
            StreamingContext context)
            : base(info, context)
        {
        }
    }

    /// <summary>
    /// Represents a user account within both SharePoint/Extranet and the CMS.
    /// </summary>
    public class SystemUser
    {
        /// <summary>
        /// The users ASP.NET membership account (used by SharePoint/Extranet; Primarily used for authentication).
        /// </summary>
        private MembershipUser m_membershipUser;

        /// <summary>
        /// The users ASP.NET profile (used by SharePoint/Extranet; Primarily used for storing user information).
        /// </summary>
        private readonly IUserProfile m_profile;

        /// <summary>
        /// The users CMS account (used internally by this app; Primarily used for holding information that cannot be stored in ASP.NET).
        /// </summary>
        private readonly User m_cmsUser;

        /// <summary>
        /// Repository to work user data.
        /// </summary>
        private readonly IUserRepository m_userRepository;

        /// <summary>
        /// Repository to work user account data.
        /// </summary>
        private readonly IAccountRepository m_accountRepository;

        /// <summary>
        /// The last name of the user.
        /// </summary>
        public string LastName
        {
            get
            {
                return m_cmsUser.LastName;
            }
            set
            {
                m_cmsUser.LastName = value;
                m_profile.LastName = value;
            }
        }

        /// <summary>
        /// The first name of the user.
        /// </summary>
        public string FirstName
        {
            get
            {
                return m_cmsUser.FirstName;
            }
            set
            {
                m_cmsUser.FirstName = value;
                m_profile.FirstName = value;
            }
        }

        /// <summary>
        /// The organisation the user belongs to.
        /// </summary>
        public string Organisation
        {
            get
            {
                return m_cmsUser.Organisation;
            }
            set
            {
                m_cmsUser.Organisation = value;
                m_profile.CompanyName = value;
            }
        }

        /// <summary>
        /// The users position within their company.
        /// </summary>
        public string Position
        {
            get
            {
                return m_cmsUser.Position;
            }
            set
            {
                m_cmsUser.Position = value;
                m_profile.JobTitle = value;
            }
        }

        /// <summary>
        /// The phone number of the user.
        /// </summary>
        public string Phone
        {
            get
            {
                return m_cmsUser.Phone;
            }
            set
            {
                m_cmsUser.Phone = value;
                m_profile.PhoneNumber = value;
            }
        }

        /// <summary>
        /// The email address of the user.
        /// </summary>
        public string Email
        {
            get { return m_cmsUser.Email; }
            set
            {
                m_cmsUser.Email = value;
                m_membershipUser.Email = value;
            }
        }

        /// <summary>
        /// The additional email address of the user.
        /// </summary>
        public string AdditionalEmail
        {
            get { return m_cmsUser.AdditionalEmail; }
            set { m_cmsUser.AdditionalEmail = value; }
        }

        /// <summary>
        /// The CreationToken assigned to the CMS user.
        /// </summary>
        public string CreationToken
        {
            get { return m_cmsUser.CreationToken; }
            set { m_cmsUser.CreationToken = null; }
        }

        /// <summary>
        /// The nationality of the user.
        /// </summary>
        public Nation Nationality
        {
            get { return m_cmsUser.Nationality; }
            set { m_cmsUser.Nationality = value; }
        }

        /// <summary>
        /// Whether the user has Super User privileges or not.
        /// </summary>
        public bool SuperUser
        {
            get { return m_cmsUser.SuperUser; }
            set { m_cmsUser.SuperUser = true; }
        }

        /// <summary>
        /// The users associated ASP.NET MembershipUser account.
        /// </summary>
        public MembershipUser MembershipUser
        {
            get { return m_membershipUser; }
            set { m_membershipUser = value; }
        }

        /// <summary>
        /// The User model for the user within the CMS database.
        /// </summary>
        public User CmsUser
        {
            get { return m_cmsUser; }
        }

        /// <summary>
        /// Creates a new SystemUser object
        /// </summary>
        /// <param name="membershipUser">The ASP.NET membership account to use for the user.</param>
        /// <param name="profile">The ASP.NET profile to use for the user.</param>
        /// <param name="cmsUser">The internal CMS account to use for the user.</param>
        /// <param name="userRepository">The user repository to use to save CMS User models.</param>
        public SystemUser(MembershipUser membershipUser, IUserProfile profile, User cmsUser, IUserRepository userRepository, IAccountRepository accountRepository)
        {
            m_membershipUser = membershipUser;
            m_profile = profile;
            m_cmsUser = cmsUser;
            m_userRepository = userRepository;
            m_accountRepository = accountRepository;

            if (MultipleProfilesCheck() && !CheckProfilesInSync())
            {
                SyncProfiles();
            }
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
                m_userRepository.Save(m_cmsUser);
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
        public IEnumerable<Account> GetAccountsWithStatus(Account.AccountStatus status)
        {
            var accountResults = m_accountRepository.Get().Where(account =>
                Equals(account.User, m_cmsUser)
                && account.Status == status);

            return accountResults;
        }

        /// <summary>
        /// Sets all accounts for the user with the status AwaitingUserCreation to Activated.
        /// </summary>
        public void ActivateAccountsAwaitingUserCreation()
        {
            var accountsToBeActivated = GetAccountsWithStatus(Account.AccountStatus.AwaitingUserCreation);
            foreach (var account in accountsToBeActivated)
            {
                account.Status = Account.AccountStatus.Activated;
                m_accountRepository.Save(account);
            }
        }

        /// <summary>
        /// Gets a enumerable of groups where the user has an active account and the passed role.
        /// </summary>
        /// <param name="role">The role to find.</param>
        /// <returns>Enumerable of groups where this user has the passed role.</returns>
        public IEnumerable<Group> GetGroupsWithRole(Account.Roles role)
        {
            var groupResults = m_accountRepository.Get().Where(account =>
                Equals(account.User, m_cmsUser)
                && account.Role == role
                && account.Status == Account.AccountStatus.Activated).Select(account => account.Group);

            return groupResults;
        }

        /// <summary>
        /// Checks to see if the user has the passed role in the passed group.
        /// </summary>
        /// <param name="role">The role to check for.</param>
        /// <param name="group">The group to get the users role from.</param>
        /// <returns>True if the user has the role in the group, false otherwise.</returns>
        public bool UserHasRoleInGroup(Account.Roles role, Group group)
        {
            var groupAccount = m_accountRepository.Get().Where(account =>
                Equals(account.User, m_cmsUser)
                && Equals(account.Group, group)
                && account.Status == Account.AccountStatus.Activated).Select(account => account.Role).FirstOrDefault();

            return groupAccount == role;
        }

        /// <summary>
        /// Checks to see if the user has an activated account in the passed group.
        /// </summary>
        /// <param name="group">The group to check for an account.</param>
        /// <returns>True if the user is in the group with an active account, false otherwise.</returns>
        public bool IsActiveInGroup(Group group)
        {
            var groupAccount = m_accountRepository.Get().Where(account =>
                Equals(account.User, m_cmsUser)
                && Equals(account.Group, group)
                && account.Status == Account.AccountStatus.Activated).FirstOrDefault();

            return groupAccount != null;
        }

        /// <summary>
        /// Checks to see if the user has an activated account with the passed role in the passed group.
        /// </summary>
        /// <param name="group">The group to check for an account.</param>
        /// <param name="role">The role the user needs to have.</param>
        /// <returns>True if the user is in the group with an active account and the specified role, false otherwise.</returns>
        public bool IsActiveInGroupWithRole(Group group, Account.Roles role)
        {
            var groupAccount = m_accountRepository.Get().Where(account =>
                Equals(account.User, m_cmsUser)
                && Equals(account.Group, group)
                && Equals(account.Role, role)
                && account.Status == Account.AccountStatus.Activated).FirstOrDefault();

            return groupAccount != null;
        }

        /// <summary>
        /// Gets all groups the user has an activated account in.
        /// </summary>
        /// <returns>IEnumerable of Groups which the user belongs to and has an activated account.</returns>
        public IEnumerable<Group> GetActiveGroups()
        {
            var groupResults = m_accountRepository.Get().Where(account =>
                Equals(account.User, m_cmsUser)
                && account.Status == Account.AccountStatus.Activated).Select(account => account.Group);

            return groupResults;
        }

        /// <summary>
        /// Checks if the user already has login credentials (an ASP.NET Membership account).
        /// </summary>
        /// <returns>True if user has login credentials, false otherwise.</returns>
        public bool HasLoginCredentials()
        {
            return MembershipUser != null;
        }

        /// <summary>
        /// Creates an ASP.NET MembershipUser using the existing CMS user model. If MembershipUser already exists does nothing.
        /// Creation token is also cleared and any accounts awaiting user creation are changed to Activated.
        /// </summary>
        public void CreateMembershipUser(string password, IMembershipService membershipService, IProfileService profileService)
        {
            if (MembershipUser == null)
            {
                MembershipUser = MembershipUserHelper.CreateUser(CmsUser, password, m_userRepository, membershipService, profileService);
            }

            ClearCreationToken();
            ActivateAccountsAwaitingUserCreation();
        }

        /// <summary>
        /// Gets the users role within the passed group.
        /// </summary>
        /// <param name="group">The group to get the role from.</param>
        /// <returns>Users role in group. Throws exception if the user is not in the group.</returns>
        public Account.Roles GetRoleInGroup(Group group)
        {
            var roleInGroup = m_accountRepository.Get().Where(account =>
                Equals(account.User, m_cmsUser)
                && account.Status == Account.AccountStatus.Activated).Select(account => account.Role).FirstOrDefault();

            if (roleInGroup == null)
            {
                throw new EntityNotFoundException(String.Format("Cannot get role as user does not have an account in the {0} group.", group.Name));
            }

            return roleInGroup;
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

            var valueToSync = string.IsNullOrEmpty((string) cmsValue) ? profileValue : cmsValue;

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
        /// <param name="repositoryFacade">The repoistory to use for accessing CMS data.</param>
        /// <returns>SystemUser for the user if found, null otherwise.</returns>
        public static SystemUser GetByUser(User user, IMembershipService membershipService, IProfileService profileService, IUserRepository userRepository, IAccountRepository accountRepository)
        {
            var membershipUser = membershipService.GetUser(user.AspNetMembershipId);

            UserProfile profile = null;
            if (membershipUser != null)
            {
                profile = profileService.GetUserProfile(membershipUser.UserName);
            }

            var systemUser = new SystemUser(membershipUser, profile, user, userRepository, accountRepository);
            return systemUser;
        }

        /// <summary>
        /// Gets a SystemUser object via a creation token.
        /// </summary>
        /// <param name="creationToken">The creation token of the user to find.</param>
        /// <param name="membershipService">The service to use for working with ASP.NET membership data.</param>
        /// <param name="profileService">The service to use for working with ASP.NET profile data.</param>
        /// <param name="repositoryFacade">The repoistory to use for accessing CMS data.</param>
        /// <returns>SystemUser for the user if the creation token exists, null otherwise.</returns>
        public static SystemUser GetByCreationToken(string creationToken, IMembershipService membershipService,
            IProfileService profileService, IUserRepository userRepository, IAccountRepository accountRepository)
        {
            var cmsUser = userRepository.Get().FirstOrDefault(user => user.CreationToken == creationToken);

            return cmsUser == null ? null : GetByUser(cmsUser, membershipService, profileService, userRepository, accountRepository);
        }

        /// <summary>
        /// Gets a SystemUser object for the currently logged in ASP.NET Membership user.
        /// </summary>
        /// <param name="membershipService">The service to use for accessing ASP.NET membership data.</param>
        /// <param name="profileService">The service to use for accessing ASP.NET profile data.</param>
        /// <param name="repositoryFacade">The repoistory to use for accessing CMS data.</param>
        /// <returns>SystemUser for the currently logged in user.</returns>
        public static SystemUser GetCurrentUser(IMembershipService membershipService, IProfileService profileService, IUserRepository userRepository, IAccountRepository accountRepository)
        {
            var currentMembershipUser = GetCurrentMembershipUser(membershipService);
            var currentProfile = GetProfileForMembershipUser(profileService, currentMembershipUser);
            var currentCmsUser = GetCmsUserByMembershipUser(userRepository, currentMembershipUser);
            
            var currentUser = new SystemUser(currentMembershipUser, currentProfile, currentCmsUser, userRepository, accountRepository);
            return currentUser;
        }

        /// <summary>
        /// Gets the CMS User domain object for the passed MembershipUser.
        /// </summary>
        /// <param name="userRepository">The repoistory to use for accessing CMS User data.</param>
        /// <param name="membershipUser">The MembershipUser of the User to get.</param>
        /// <returns>User object for the passed MembershipUser or null if the user does not exist in the CMS.</returns>
        private static User GetCmsUserByMembershipUser(IUserRepository userRepository, MembershipUser membershipUser)
        {
            var providerKey = GetProviderUserKeyAsGuid(membershipUser);
            var cmsUser = userRepository.Get().FirstOrDefault(user => user.AspNetMembershipId == providerKey);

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
        private static UserProfile GetProfileForMembershipUser(IProfileService profileService, MembershipUser membershipUser)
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
                new {CmsKey = "FirstName",    ProfileKey = "FirstName"},
                new {CmsKey = "LastName",     ProfileKey = "LastName"},
                new {CmsKey = "Organisation", ProfileKey = "CompanyName"},
                new {CmsKey = "Position",     ProfileKey = "JobTitle"},
                new {CmsKey = "Phone",        ProfileKey = "PhoneNumber"}
            };

            return propertyKeys;
        }
    }
}