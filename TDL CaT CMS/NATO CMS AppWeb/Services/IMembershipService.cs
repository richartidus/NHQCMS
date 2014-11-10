using System.Web.Security;

namespace Nato.Cms.App.Web.Services
{
    /// <summary>
    /// Interface for the MembershipService.
    /// </summary>
    public interface IMembershipService
    {
        MembershipUser GetUser();
        MembershipUser GetUser(string userName);
        MembershipUser CreateUser(string userName, string password, string email);
        bool DeleteUser(string userName);
    }
}
