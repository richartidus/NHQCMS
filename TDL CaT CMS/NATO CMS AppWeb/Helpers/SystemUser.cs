using System;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.Security;
using Nato.Cms.App.Web.AspNetMembership;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Exception thrown if a request is made that requiers a user to be logged in to ASP.NET membership.
    /// </summary>
    [Serializable]
    public class UserNotLoggedInException : Exception
    {
        public UserNotLoggedInException()
        {
        }

        public UserNotLoggedInException(string message)
            : base(message)
        {
        }

        public UserNotLoggedInException(string message, Exception inner)
            : base(message, inner)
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
    /// Exception thrown if a required MembershipUser or User model is null.
    /// </summary>
    [Serializable]
    public class NullUserException : Exception
    {
        public NullUserException()
        {
        }

        public NullUserException(string message) : base(message)
        {
        }

        public NullUserException(string message, Exception inner) : base(message, inner)
        {
        }

        protected NullUserException(
            SerializationInfo info,
            StreamingContext context) : base(info, context)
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
        private UserProfile m_profile;

        /// <summary>
        /// The users CMS account (used internally by this app; Primarily used for holding information that cannot be stored in ASP.NET).
        /// </summary>
        private User m_cmsUser;

        /// <summary>
        /// User repository to work with CMS User model data.
        /// </summary>
        private IUserRepository m_userRepository;

        /// <summary>
        /// The first name of the user.
        /// </summary>
        public string FirstName
        {
            get
            {
                //If ASP.NET profile and CMS model are different, sync them.
                if (!string.Equals(m_cmsUser.FirstName, m_profile.FirstName))
                {
                    SyncProfiles();
                }

                return m_cmsUser.FirstName;
            }
            set
            {
                m_cmsUser.FirstName = value;
                m_profile.FirstName = value;
            }
        }

        /// <summary>
        /// The last name of the user.
        /// </summary>
        public string LastName
        {
            get
            {
                //If ASP.NET profile and CMS model are different, sync them.
                if (!string.Equals(m_cmsUser.LastName, m_profile.LastName))
                {
                    SyncProfiles();
                }

                return m_cmsUser.LastName;
            }
            set
            {
                m_cmsUser.LastName = value;
                m_profile.LastName = value;
            }
        }

        /// <summary>
        /// The organisation the user belongs to.
        /// </summary>
        public string Organisation
        {
            get
            {
                //If ASP.NET profile and CMS model are different, sync them.
                if (!string.Equals(m_cmsUser.Organisation, m_profile.CompanyName))
                {
                    SyncProfiles();
                }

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
                //If ASP.NET profile and CMS model are different, sync them.
                if (!string.Equals(m_cmsUser.Position, m_profile.JobTitle))
                {
                    SyncProfiles();
                }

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
                //If ASP.NET profile and CMS model are different, sync them.
                if (!string.Equals(m_cmsUser.Phone, m_profile.PhoneNumber))
                {
                    SyncProfiles();
                }

                return m_cmsUser.Phone;
            }
            set
            {
                m_cmsUser.Phone = value;
                m_profile.PhoneNumber = value;
            }
        }

        /// <summary>
        /// Creates a new SystemUser object
        /// </summary>
        /// <param name="membershipUser">The ASP.NET membership account to use for the user.</param>
        /// <param name="profile">The ASP.NET profile to use for the user.</param>
        /// <param name="cmsUser">The internal CMS account to use for the user.</param>
        /// <param name="userRepository">The user repository to use to save CMS User models.</param>
        public SystemUser(MembershipUser membershipUser, UserProfile profile, User cmsUser, IUserRepository userRepository)
        {
            m_membershipUser = membershipUser;
            m_profile = profile;
            m_cmsUser = cmsUser;
            m_userRepository = userRepository;
        }

        /// <summary>
        /// Saves and commits any changes made to the ASP.NET Profile and CMS model.
        /// </summary>
        private void SaveChanges()
        {
            m_userRepository.Save(m_cmsUser);
            m_profile.Save();
        }

        /// <summary>
        /// Sync the ASP.NET Profile and the CMS model to have the same data. The CMS data takes priority unless it is null.
        /// </summary>
        private void SyncProfiles()
        {
            if (m_membershipUser == null || m_cmsUser == null)
            {
                throw new NullUserException("Profiles cannot be synced unless the user exists in both SharePoint and the CMS.");
            }

            var propertyKeys = new[]
            {
                new {CmsKey = "FirstName",    ProfileKey = "FirstName"},
                new {CmsKey = "LastName",     ProfileKey = "LastName"},
                new {CmsKey = "Organisation", ProfileKey = "CompanyName"},
                new {CmsKey = "Position",     ProfileKey = "JobTitle"},
                new {CmsKey = "Phone",        ProfileKey = "PhoneNumber"}
            };
            foreach (var keys in propertyKeys)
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

            var valueToSync = cmsValue ?? profileValue;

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
        /// Gets a SystemUser object for the currently logged in ASP.NET Membership user.
        /// </summary>
        /// <param name="membershipService">The service to use for accessing ASP.NET membership data.</param>
        /// <param name="profileService">The service to use for accessing ASP.NET profile data.</param>
        /// <param name="userRepository">The repoistory to use for accessing CMS User data.</param>
        /// <returns>SystemUser for the currently logged in user.</returns>
        public static SystemUser GetCurrentUser(IMembershipService membershipService, IProfileService profileService, IUserRepository userRepository)
        {
            var currentMembershipUser = GetCurrentMembershipUser(membershipService);
            var currentProfile = GetProfileForMembershipUser(profileService, currentMembershipUser);
            var currentCmsUser = GetCmsUserByMembershipUser(userRepository, currentMembershipUser);
            
            var currentUser = new SystemUser(currentMembershipUser, currentProfile, currentCmsUser, userRepository);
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
    }
}