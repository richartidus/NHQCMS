using System;
using System.Text.RegularExpressions;
using System.Web.Security;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Users.AspNet
{
    /// <summary>
    /// Methods for working with user accounts within SharePoint/Extranet Collaboration Manager/ASP.NET Membership.
    /// </summary>
    public static class MembershipUserHelper
    {
        /// <summary>
        /// Regex to check if username contains any invalid characters.
        /// </summary>
        private const string ALLOWED_USERNAME_REGEX = "[^a-zA-Z]";

        /// <summary>
        /// Creates a new user in ASP .NET Membership (incl. SharePoint & Extranet) using an existing user from the CMS database.
        /// The new user will have no permissions to any SharePoint site and can only log in.
        /// </summary>
        /// <returns>MembershipUser object representing the new user.</returns>
        public static MembershipUser CreateUser(User cmsUser, string password, IUserRepository userRepository, IMembershipService membershipService, IProfileService profileService)
        {
            var userName = GetUniqueUsername(cmsUser.LastName, cmsUser.FirstName, membershipService);
            var membershipUser = CreateMembershipUser(userName, password, cmsUser, membershipService, profileService);

            if (membershipUser.ProviderUserKey != null)
            {
                cmsUser.AspNetMembershipId = new Guid(membershipUser.ProviderUserKey.ToString());
                userRepository.Save(cmsUser);
            }
            else
            {
                membershipService.DeleteUser(userName);
                throw new MembershipCreateUserException("Provider user key was not set.");
            }
            
            return membershipUser;
        }

        /// <summary>
        /// Converts a users last & first name into a unique username with only valid characters in it.
        /// </summary>
        /// <param name="lastName">The last name of the user.</param>
        /// <param name="firstName">The first name of the user.</param>
        /// <param name="membershipService">The IMembershipService to use for working with ASP.NET membership data.</param>
        /// <returns>Username in the format [Last Name][FirstInitial][Unique 2 digit number] (e.g. Newman Ben -> NewmanB01).</returns>
        public static string GetUniqueUsername(string lastName, string firstName, IMembershipService membershipService)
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

                if (membershipService.GetUser(userName) == null)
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
        /// <param name="membershipService">The MembershipService to use for working with ASP.NET Membership.</param>
        /// <param name="profileService">The service to use to work with ASP.NET profiles.</param>
        /// <returns>MembershipUser of the new user, or null on creation failure.</returns>
        public static MembershipUser CreateMembershipUser(string userName, string password, User model, IMembershipService membershipService, IProfileService profileService)
        {
            var membershipUser = membershipService.CreateUser(userName, password, model.Email);

            var profile = profileService.GetUserProfile(userName);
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
