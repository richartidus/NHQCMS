using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Extensions
{
    /// <summary>
    /// Extension methods for the <see cref="Role"/> class.
    /// </summary>
    public static class RoleExtensions
    {
        /// <summary>
        /// Returns a boolean value as to whether the Role is <see cref="Role.NatoHeadOfDelegation"/>
        /// or <see cref="Role.LimitedHeadOfDelegation"/>.
        /// </summary>
        /// <param name="role">Role to check.</param>
        /// <returns>
        /// Boolean value as to whether the Role is <see cref="Role.NatoHeadOfDelegation"/>
        /// or <see cref="Role.LimitedHeadOfDelegation"/>.
        /// </returns>
        public static bool IsHeadOfDelegation(this Role role)
        {
            return role == Role.LimitedHeadOfDelegation
                || role == Role.NatoHeadOfDelegation;
        }
    }
}
