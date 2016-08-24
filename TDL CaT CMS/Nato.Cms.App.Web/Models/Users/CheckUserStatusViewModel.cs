using System.Web.Security;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// View model for checking a user's status.
    /// </summary>
    public class CheckUserStatusViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CheckUserStatusViewModel"/> class.
        /// </summary>
        /// <param name="email">The user's email</param>
        public CheckUserStatusViewModel(int id, string email)
        {
            Id = id;
            Email = email;
        }

        /// <summary>
        /// Gets the user's identifier.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the user's email.
        /// </summary>
        public string Email { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the user has been created.
        /// </summary>
        public bool HasNoCreationToken { get; internal set; } = true;

        /// <summary>
        /// Gets a value indicating whether the Creation email has been resent.
        /// </summary>
        public bool CreationEmailResent { get; internal set; } = false;

        /// <summary>
        /// Gets a value indicating whether the user has an associated extranet account.
        /// </summary>
        public bool HasExtranetAccount { get; internal set; } = true;

        /// <summary>
        /// Gets the extranet user details.
        /// </summary>
        public MembershipUser ExtranetUser { get; internal set; }

        /// <summary>
        /// Gets a value indicating whether the user is listed in the SharePoint owners group.
        /// </summary>
        public bool IsInSharePointOwnerGroup { get; internal set; } = true;

        /// <summary>
        /// Gets a value indicating whether the user is listed in the SharePoint site users.
        /// </summary>
        public bool IsInSharePointSiteUsers { get; internal set; } = true;
    }
}
