using System;
using System.Text.RegularExpressions;
using System.Web.Security;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.AspNetMembership
{
    /// <summary>
    /// Methods for working with user accounts in the CMS and within SharePoint/Extranet Collaboration Manager/ASP.NET Membership.
    /// </summary>
    public class UserHelper
    {
        /// <summary>
        /// Regex to check if username contains any invalid characters.
        /// </summary>
        private const string ALLOWED_USERNAME_REGEX = "[^a-zA-Z]";

        /// <summary>
        /// Service to work with ASP.NET membership.
        /// </summary>
        private readonly IMembershipService m_membershipService = default(IMembershipService);

        /// <summary>
        /// Service to work with ASP.NET profiles.
        /// </summary>
        private readonly IProfileService m_profileService = default(IProfileService);

        /// <summary>
        /// Repository to use for User data.
        /// </summary>
        private readonly IUserRepository m_userRepository = default(IUserRepository);

        /// <summary>
        /// Creates a new instance of the UserHelper.
        /// </summary>
        /// <param name="membershipService">The MembershipService to use.</param>
        /// <param name="profileService">The ProfileService to use.</param>
        /// <param name="userRepository">The UserRepository to use.</param>
        public UserHelper(IMembershipService membershipService, IProfileService profileService, IUserRepository userRepository)
        {
            m_membershipService = membershipService;
            m_profileService = profileService;
            m_userRepository = userRepository;
        }

        /// <summary>
        /// Creates a new user in ASP .NET Membership (incl. SharePoint & Extranet) and adds the user to the CMS database.
        /// The new user will have no permissions to any SharePoint site and can only log in.
        /// </summary>
        /// <returns>User object representing the new user.</returns>
        public User CreateUser(User model)
        {
            var userName = GetUniqueUsername(model.LastName, model.FirstName);
            var membershipUser = CreateMembershipUser(userName, userName, model);

            if (membershipUser.ProviderUserKey != null)
            {
                model.AspNetMembershipId = new Guid(membershipUser.ProviderUserKey.ToString());
                m_userRepository.Save(model);
            }
            else
            {
                m_membershipService.DeleteUser(userName);
                throw new MembershipCreateUserException("Provider user key was not set.");
            }
            
            return model;
        }

        /// <summary>
        /// Converts a users last & first name into a unique username with only valid characters in it.
        /// </summary>
        /// <param name="lastName">The last name of the user.</param>
        /// <param name="firstName">The first name of the user.</param>
        /// <returns>Username in the format [Last Name][FirstInitial][Unique 2 digit number] (e.g. Newman Ben -> NewmanB01).</returns>
        public string GetUniqueUsername(string lastName, string firstName)
        {
            var regex = new Regex(ALLOWED_USERNAME_REGEX);

            //Escape last name
            var escapedLastName = regex.Replace(lastName, "");
            if (escapedLastName == string.Empty)
            {
                throw new ArgumentException("Last name does not contain any alphabetical characters.");
            }

            //Check first initial is letter
            if (regex.IsMatch(firstName.Substring(0, 1)))
            {
                throw new ArgumentException("First name can only start with an alphabetical character.");
            }

            var baseUserName = escapedLastName + firstName.Substring(0, 1).ToUpper();

            //Search for a unique username by incrementing number and checking if user exists.
            var nameIsUnique = false;
            var uniqueNumber = 1;
            var userName = string.Empty;
            while (!nameIsUnique)
            {
                userName = string.Format(baseUserName + "{0:D2}", uniqueNumber);

                if (m_membershipService.GetUser(userName) == null)
                {
                    nameIsUnique = true;
                }
                else
                {
                    uniqueNumber++;
                    if (uniqueNumber > 99)
                    {
                        throw new Exception("More than 99 users with the same name exist in the system.");
                    }
                }
            }

            return userName;
        }

        /// <summary>
        /// Creates a new user in the ASP.NET Membership database, used by SharePoint/Extranet Collaboration Manager.
        /// </summary>
        /// <param name="userName">The username the user will use to log in.</param>
        /// <param name="password">The password the user will use to log in.</param>
        /// <param name="model">The User model of the user.</param>
        /// <returns>MembershipUser of the new user, or null on creation failure.</returns>
        public MembershipUser CreateMembershipUser(string userName, string password, User model)
        {
            var membershipUser = m_membershipService.CreateUser(userName, password, model.Email);

            var profile = m_profileService.GetUserProfile(userName);
            profile.FirstName = model.FirstName;
            profile.LastName = model.LastName;
            profile.CompanyName = model.Organisation;
            profile.JobTitle = model.Position;
            profile.PhoneNumber = model.Phone;
            profile.Save();

            return membershipUser;
        }
    }
}
