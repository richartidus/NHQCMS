using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Grants an account the specified permission, regardless of other permission settings in the system.
    /// </summary>
    public class AccountPermission : DataStoreEntityBase
    {
        /// <summary>
        /// Grants a permission to an account.
        /// </summary>
        /// <param name="account">The account the permission is for.</param>
        /// <param name="permission">The permission being granted to the account.</param>
        public AccountPermission(Account account, Permission permission)
        {
            Account = account;
            Permission = permission;
        }

        /// <summary>
        /// Parameterless constructor for Entity Framework.
        /// </summary>
        public AccountPermission()
        {
        }

        /// <summary>
        /// The ID of the account the permission is for.
        /// Used by model mapping to define unique index.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// The account being granted a permission.
        /// </summary>
        public virtual Account Account { get; set; }

        /// <summary>
        /// The permission being granted to the account.
        /// </summary>
        public Permission Permission { get; set; }
    }
}
