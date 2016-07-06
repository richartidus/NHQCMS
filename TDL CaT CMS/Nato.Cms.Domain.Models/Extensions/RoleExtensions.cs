using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Extensions
{
    /// <summary>
    /// Extension methods for the <see cref="AccountRole"/> class.
    /// </summary>
    public static class RoleExtensions
    {
        /// <summary>
        /// Returns a boolean value as to whether the Role is <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        /// <param name="role">Role to check.</param>
        /// <returns>
        /// Boolean value as to whether the Role is <see cref="AccountRole.HeadOfDelegation"/>.
        /// </returns>
        public static bool IsHeadOfDelegation(this AccountRole role)
        {
            return role == AccountRole.HeadOfDelegation;
        }
    }
}
