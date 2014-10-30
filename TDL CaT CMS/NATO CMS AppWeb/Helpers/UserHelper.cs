using System;
using System.Web.Security;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Helpers
{
    public class UserHelper
    {
        /// <summary>
        /// Service to work with ASP.NET membership.
        /// </summary>
        private readonly IMembershipService m_membershipService = default(IMembershipService);

        public UserHelper(IMembershipService membershipService)
        {
            m_membershipService = membershipService;
        }

        /// <summary>
        /// Creates a new user in ASP .NET Membership (incl. SharePoint & Extranet) and adds the user to the CMS database.
        /// The new user will have no permissions to any SharePoint site and can only log in.
        /// </summary>
        /// <returns>User object representing the new user.</returns>
        public User CreateUser(UserViewModel model)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Converts a users last & first name into a unique username with only valid characters in it.
        /// </summary>
        /// <param name="lastName">The last name of the user.</param>
        /// <param name="firstName">The first name of the user.</param>
        /// <returns>Username in the format [Last Name][FirstInitial][Unique 2 digit number] (e.g. Newman Ben -> NewmanB01).</returns>
        public string GetUniqueUsername(string lastName, string firstName)
        {
            //Escape last name
            var escapedLastNameArray = lastName.ToCharArray();
            escapedLastNameArray = Array.FindAll(escapedLastNameArray, (c => (char.IsLetter(c))));
            var escapedLastName = new string(escapedLastNameArray);
            if (escapedLastName == string.Empty)
            {
                throw new ArgumentException("Last name does not contain any alphabetical characters.");
            }

            //Check first initial is letter
            if (!char.IsLetter(firstName, 0))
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
        /// Creates a new, active ASP .NET Membership user. This user will be used by SharePoint and Extranet Collaboration Manager.
        /// </summary>
        /// <param name="username">Username user will log in with.</param>
        /// <param name="password">Password user will log in with.</param>
        /// <param name="email">Email address user can be contacted at.</param>
        /// <param name="securityQuestion">Security question user is asked during a password reset.</param>
        /// <param name="securityQuestionAnswer">Security question answer that is used during a password reset.</param>
        /// <param name="result">The result of the Membership.CreateUser call.</param>
        /// <returns>MembershipUser for the new user account.</returns>
        public MembershipUser CreateActiveAspNetUser(
            string username, string password, string email, string securityQuestion, string securityQuestionAnswer, out MembershipCreateStatus? result)
        {
            throw new NotImplementedException();
        }
    }
}
