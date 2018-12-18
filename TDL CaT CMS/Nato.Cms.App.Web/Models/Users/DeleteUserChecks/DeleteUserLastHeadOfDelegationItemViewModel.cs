using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single group that the <see cref="User"/> being deleted is last head of delegation.
    /// </summary>
    public class DeleteUserLastHeadOfDelegationItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastHeadOfDelegationItemViewModel"/> class.
        /// </summary>
        /// <param name="group">The group to initialize the view model with.</param>
        public DeleteUserLastHeadOfDelegationItemViewModel(Group group)
        {
            group.EnsureNotNull("group");

            GroupId = group.Id;
            GroupName = group.Name;
            LastHeadOfDelegationFullName = group.Accounts.Where(a => a.Role == AccountRole.HeadOfDelegation)
                .Select(a => a.User.DisplayName).SingleOrDefault();
            UserId = group.Accounts.Where(a => a.Role == AccountRole.HeadOfDelegation)
                .Select(a => a.User.Id).SingleOrDefault();
        }

        /// <summary>
        /// Gets the GroupId of the group.
        /// </summary>
        [Required]
        public int? GroupId { get; private set; }

        /// <summary>
        /// Gets the Name of the group.
        /// </summary>
        public string GroupName { get; private set; }

        /// <summary>
        /// Gets the full name of last group manager user.
        /// </summary>
        public string LastHeadOfDelegationFullName { get; private set; }

        /// <summary>
        /// Gets the userId of user being deleted.
        /// </summary>
        [Required]
        public int? UserId { get; private set; }
    }
}