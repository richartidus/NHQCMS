using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a permission that is applied globally across the CMS for a user type.
    /// </summary>
    public class GlobalPermission : DataStoreEntityBase
    {
        /// <summary>
        /// The role the permission is for.
        /// </summary>
        public Account.Roles Role { get; set; }

        /// <summary>
        /// The permission the role has.
        /// </summary>
        public Permission Permission { get; set; }

        /// <summary>
        /// Creates a permission for a role.
        /// </summary>
        /// <param name="role">The role the permission is for.</param>
        /// <param name="permission">The permission for the role.</param>
        public GlobalPermission(Account.Roles role, Permission permission)
        {
            Role = role;
            Permission = permission;
        }

        /// <summary>
        /// Parameterless constructor used be Entity Framework.
        /// </summary>
        protected GlobalPermission() { }
    }
}
