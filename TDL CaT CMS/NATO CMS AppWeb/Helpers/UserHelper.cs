using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Helper for User objects
    /// </summary>
    public static class UserHelper
    {
        /// <summary>
        /// Returns the full name of a user, by providing the user object
        /// </summary>
        /// <param name="user">User to retrieve a full name for</param>
        /// <returns>Full user name of a user</returns>
        public static string GetFullUserName(User user)
        {
            var returnValue = "";
            if(user != null)
            {
                returnValue = string.Format("{0} {1}", user.FirstName, user.LastName);
            }
            else
            {
                throw new ArgumentNullException("User", "User cannot be null.");
            }
            return returnValue;
        }

    }
}