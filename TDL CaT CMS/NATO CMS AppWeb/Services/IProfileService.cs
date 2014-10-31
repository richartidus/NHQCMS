using Nato.Cms.App.Web.AspNetMembership;

namespace Nato.Cms.App.Web.Services
{
    /// <summary>
    /// Interface for the MembershipService.
    /// </summary>
    public interface IProfileService
    {
        UserProfile GetUserProfile();
        UserProfile GetUserProfile(string userName);
    }
}
