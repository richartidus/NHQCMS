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
    }
}
