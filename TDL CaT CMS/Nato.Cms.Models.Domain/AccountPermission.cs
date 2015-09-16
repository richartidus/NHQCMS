using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Grants an account the specified permission, regardless of other permission settings in the system.
    /// </summary>
    public class AccountPermission : DataStoreEntityBase
    {
        /// <summary>
        /// The account being granted a permission.
        /// </summary>
        public Account Account { get; set; }

        /// <summary>
        /// The permission being granted to the account.
        /// </summary>
        public Permission Permission { get; set; }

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
    }
}
