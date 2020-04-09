using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single <see cref="Group"/> that the <see cref="User"/> being deleted is last <see cref="AccountRole.HeadOfDelegation"/>.
    /// </summary>
    public class DeleteUserLastHeadOfDelegationItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastHeadOfDelegationItemViewModel"/> class.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to initialize the <see cref="DeleteUserLastHeadOfDelegationItemViewModel"/> with.</param>
        /// <param name="userId">The <see cref="User"/> identifier to initialize the <see cref="DeleteUserLastHeadOfDelegationItemViewModel"/> with.</param>
        public DeleteUserLastHeadOfDelegationItemViewModel(Group group, int userId)
        {
            group.EnsureNotNull(nameof(group));

            GroupId = group.Id;
            GroupName = group.Name;
            LastHeadOfDelegationFullName = group
                .Accounts
                .FirstOrDefault(a => a.User.Id == userId)
                .User
                .DisplayName;
            UserId = userId;
        }

        /// <summary>
        /// Gets the Id of the <see cref="Group"/>.
        /// </summary>
        [Required]
        public int? GroupId { get; private set; }

        /// <summary>
        /// Gets the <see cref="Group.Name"/>.
        /// </summary>
        public string GroupName { get; private set; }

        /// <summary>
        /// Gets the name of the last <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        public string LastHeadOfDelegationFullName { get; private set; }

        /// <summary>
        /// Gets the Id of the <see cref="User"/> being deleted.
        /// </summary>
        [Required]
        public int? UserId { get; private set; }
    }
}