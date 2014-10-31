using Nato.Cms.App.Web.AspNetMembership;

namespace Nato.Cms.App.Web.Services
{
    /// <summary>
    /// Service for interacting with the ASP.NET Profile provider.
    /// </summary>
    public class ProfileService : IProfileService
    {
        /// <summary>
        /// Gets the user profile for the currently logged in user.
        /// </summary>
        /// <returns>UserProfile of the user, or null on failure.</returns>
        public UserProfile GetUserProfile()
        {
            return UserProfile.GetUserProfile();
        }

        /// <summary>
        /// Gets the user profile for the passed username.
        /// </summary>
        /// <param name="userName">The username of the profile to get.</param>
        /// <returns>UserProfile of the user, or null on failure.</returns>
        public UserProfile GetUserProfile(string userName)
        {
            return UserProfile.GetUserProfile(userName);
        }
    }
}