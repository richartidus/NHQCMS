using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Services.GroupServices.AdditionalRolesService
{
    /// <summary>
    /// Account role that represents an additional role associated to a <see cref="Group"/>.
    /// </summary>
    public class AccountAdditionalRole
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccountAdditionalRole"/> class.
        /// </summary>
        /// <param name="group">Group that has the <see cref="Account"/> that has been associated to the role.</param>
        /// <param name="user">User that has been associated to the role.</param>
        /// <param name="accountRole">Account role that has been associated to.</param>
        public AccountAdditionalRole(Group group, User user, AdditionalRole accountRole)
        {
            accountRole.EnsureNotNull(nameof(accountRole));
            group.EnsureNotNull(nameof(group));

            Group = group;
            User = user;
            Role = accountRole;
        }

        /// <summary>
        /// Gets or sets the <see cref="Group"/> that is be associated.
        /// </summary>
        public Group Group { get; set; }

        /// <summary>
        /// Gets or sets the user that has been associated with the role.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Gets or sets the role that is being assigned to.
        /// </summary>
        public AdditionalRole Role { get; set; }
    }
}
