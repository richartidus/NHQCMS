using System.Web.Security;

namespace Nato.Cms.Domain.Services.UserService.AspNet.MembershipService
{
    /// <summary>
    /// Interface for the MembershipService.
    /// </summary>
    public interface IMembershipService
    {
        MembershipUser GetUser();

        MembershipUser GetUser(string userName);

        MembershipUser GetUser(object providerUserKey);

        MembershipUser CreateUser(string userName, string password, string email);

        bool DeleteUser(string userName);

        void UpdateUser(MembershipUser membershipUser);
    }
}
