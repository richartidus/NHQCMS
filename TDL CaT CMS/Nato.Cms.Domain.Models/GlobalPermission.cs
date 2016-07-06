using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a permission that is applied globally across the CMS for a user type.
    /// </summary>
    public class GlobalPermission : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalPermission"/> class.
        /// </summary>
        /// <param name="role">The role the permission is for.</param>
        /// <param name="permission">The permission for the role.</param>
        public GlobalPermission(PermissionRole role, Permission permission)
        {
            Role = role;
            Permission = permission;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalPermission"/> class.
        /// </summary>
        protected GlobalPermission()
        {
        }

        /// <summary>
        /// Gets or sets the role the permission is for.
        /// </summary>
        public PermissionRole Role { get; protected set; }

        /// <summary>
        /// Gets or sets the permission the role has.
        /// </summary>
        public Permission Permission { get; protected set; }
    }
}
