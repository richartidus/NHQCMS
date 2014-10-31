using System;
using System.Web.Profile;
using System.Web.Security;

namespace Nato.Cms.App.Web.AspNetMembership
{
    /// <summary>
    /// Represents a users profile in ASP.NET Membership.
    /// </summary>
    public class UserProfile : ProfileBase
    {
        /// <summary>
        /// The first name of the user.
        /// </summary>
        [SettingsAllowAnonymous(false)]
        public string FirstName
        {
            get { return GetPropertyValue("FirstName") as string; }
            set { SetPropertyValue("FirstName", value); }
        }

        /// <summary>
        /// The last name of the user.
        /// </summary>
        [SettingsAllowAnonymous(false)]
        public string LastName
        {
            get { return GetPropertyValue("LastName") as string; }
            set { SetPropertyValue("LastName", value); }
        }

        /// <summary>
        /// The company the user belongs to.
        /// </summary>
        [SettingsAllowAnonymous(false)]
        public string CompanyName
        {
            get { return GetPropertyValue("CompanyName") as string; }
            set { SetPropertyValue("CompanyName", value); }
        }

        /// <summary>
        /// The users job title.
        /// </summary>
        [SettingsAllowAnonymous(false)]
        public string JobTitle
        {
            get { return GetPropertyValue("JobTitle") as string; }
            set { SetPropertyValue("JobTitle", value); }
        }

        /// <summary>
        /// The users phone number.
        /// </summary>
        [SettingsAllowAnonymous(false)]
        public string PhoneNumber
        {
            get { return GetPropertyValue("PhoneNumber") as string; }
            set { SetPropertyValue("PhoneNumber", value); }
        }

        /// <summary>
        /// Bool if the user needs to change their password at next login. This is only used by Extranet Collaboration Manager.
        /// </summary>
        [SettingsAllowAnonymous(false)]
        public bool ChangePasswordAtNextLogin
        {
            get { return Convert.ToBoolean(GetPropertyValue("ChangePasswordAtNextLogin")); }
            set { SetPropertyValue("ChangePasswordAtNextLogin", value); }
        }

        /// <summary>
        /// URL of the users website
        /// </summary>
        [SettingsAllowAnonymous(false)]
        public string HomeUrl
        {
            get { return GetPropertyValue("HomeUrl") as string; }
            set { SetPropertyValue("HomeUrl", value); }
        }

        /// <summary>
        /// Gets the user profile for the passed username.
        /// </summary>
        /// <param name="username">The username of the profile to get.</param>
        /// <returns>UserProfile of the username passed, null if not found.</returns>
        public static UserProfile GetUserProfile(string username)
        {
            return Create(username) as UserProfile;
        }

        /// <summary>
        /// Gets the user profile for the currently logged in user.
        /// </summary>
        /// <returns>UserProfile for the current user, or null on failure.</returns>
        public static UserProfile GetUserProfile()
        {
            UserProfile returnVal;
            var currentUser = Membership.GetUser();

            if (currentUser != null)
            {
                returnVal = Create(currentUser.UserName) as UserProfile;
            }
            else
            {
                returnVal = null;
            }

            return returnVal;
        }
    }
}