namespace Nato.Cms.Domain.Services.UserService.AspNet.ProfileService
{
    /// <summary>
    /// Interface for the MembershipService.
    /// </summary>
    public interface IProfileService
    {
        UserProfile GetUserProfile(string userName);
    }
}
