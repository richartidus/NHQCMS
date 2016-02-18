using Nato.Cms.App.Web.Users.AspNet;

namespace Nato.Cms.Domain.Services.UserService.AspNet.ProfileService
{
    /// <summary>
    /// Service for interacting with the ASP.NET Profile provider.
    /// </summary>
    public class ProfileService : IProfileService
    {
        /// <summary>
        /// Gets the user profile for the passed user name.
        /// </summary>
        /// <param name="userName">The user name of the profile to get.</param>
        /// <returns>UserProfile of the user, or null on failure.</returns>
        public UserProfile GetUserProfile(string userName)
        {
            return UserProfile.GetUserProfile(userName);
        }
    }
}
