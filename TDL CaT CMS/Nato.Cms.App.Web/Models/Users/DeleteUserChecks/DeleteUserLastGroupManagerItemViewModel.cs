using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single group that the <see cref="User"/> being deleted is last <see cref="AccountRole.GroupManager"/> for.
    /// </summary>
    public class DeleteUserLastGroupManagerItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastGroupManagerItemViewModel"/> class.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to initialize the <see cref="DeleteUserLastGroupManagerItemViewModel"/> with.</param>
        public DeleteUserLastGroupManagerItemViewModel(Group group)
        {
            group.EnsureNotNull(nameof(group));

            GroupId = group.Id;
            GroupName = group.Name;
            LastGroupManagerFullName = group
                .Accounts
                .SingleOrDefault(a => a.Role == AccountRole.GroupManager)
                .User
                .DisplayName;
            UserId = group
                .Accounts
                .SingleOrDefault(a => a.Role == AccountRole.GroupManager)
                .User
                .Id;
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
        /// Gets the name of the last <see cref="AccountRole.GroupManager"/>.
        /// </summary>
        public string LastGroupManagerFullName { get; private set; }

        /// <summary>
        /// Gets the Id of <see cref="User"/> being deleted.
        /// </summary>
        [Required]
        public int? UserId { get; private set; }
    }
}