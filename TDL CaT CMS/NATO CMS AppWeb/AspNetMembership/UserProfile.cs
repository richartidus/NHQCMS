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
            get { return base["FirstName"] as string; }
            set { base["FirstName"] = value; }
        }

        /// <summary>
        /// The last name of the user.
        /// </summary>
        [SettingsAllowAnonymous(false)]
        public string LastName
        {
            get { return base["LastName"] as string; }
            set { base["LastName"] = value; }
        }

        /// <summary>
        /// The company the user belongs to.
        /// </summary>
        [SettingsAllowAnonymous(false)]
        public string CompanyName
        {
            get { return base["CompanyName"] as string; }
            set { base["CompanyName"] = value; }
        }

        /// <summary>
        /// The users job title.
        /// </summary>
        [SettingsAllowAnonymous(false)]
        public string JobTitle
        {
            get { return base["JobTitle"] as string; }
            set { base["JobTitle"] = value; }
        }

        /// <summary>
        /// The users phone number.
        /// </summary>
        [SettingsAllowAnonymous(false)]
        public string PhoneNumber
        {
            get { return base["PhoneNumber"] as string; }
            set { base["PhoneNumber"] = value; }
        }

        /// <summary>
        /// Bool if the user needs to change their password at next login. This is only used by Extranet Collaboration Manager.
        /// </summary>
        [SettingsAllowAnonymous(false)]
        public bool ChangePasswordAtNextLogin
        {
            get { return Convert.ToBoolean(base["ChangePasswordAtNextLogin"]); }
            set { base["ChangePasswordAtNextLogin"] = value; }
        }

        /// <summary>
        /// URL of the users website
        /// </summary>
        [SettingsAllowAnonymous(false)]
        public string HomeUrl
        {
            get { return base["HomeUrl"] as string; }
            set { base["HomeUrl"] = value; }
        }

        public static UserProfile GetUserProfile(string username)
        {
            return Create(username) as UserProfile;
        }

        public static UserProfile GetUserProfile()
        {
            return Create(Membership.GetUser().UserName) as UserProfile;
        }
    }
}