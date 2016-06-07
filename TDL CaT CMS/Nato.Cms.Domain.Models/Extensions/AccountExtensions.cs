using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Extensions
{
    /// <summary>
    /// Extension methods for the <see cref="Account"/> class.
    /// </summary>
    public static class AccountExtensions
    {
        /// <summary>
        /// Returns a boolean value as to whether the account is a <see cref="Role.NatoHeadOfDelegation"/>
        /// or a <see cref="Role.LimitedHeadOfDelegation"/> account.
        /// </summary>
        /// <param name="account">Account to determine is a <see cref="Role.NatoHeadOfDelegation"/> or a <see cref="Role.LimitedHeadOfDelegation"/>.</param>
        /// <returns>
        /// Boolean value as to whether the account is a <see cref="Role.NatoHeadOfDelegation"/>
        /// or a <see cref="Role.LimitedHeadOfDelegation"/> account.
        /// </returns>
        public static bool IsHeadOfDelegation(this Account account)
        {
            return account.Role == Role.LimitedHeadOfDelegation
                || account.Role == Role.NatoHeadOfDelegation;
        }
    }
}
