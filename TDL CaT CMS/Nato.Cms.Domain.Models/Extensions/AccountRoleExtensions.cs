using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models.Attributes.AccountRole;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Extensions
{
    /// <summary>
    /// Extension methods for the <see cref="AccountRole"/> enum.
    /// </summary>
    public static class AccountRoleExtensions
    {
        /// <summary>
        /// Retrieve the <see cref="PermissionRole"/> equivalent for a <see cref="AccountRole"/>.
        /// </summary>
        /// <param name="role">Role to retrieve <see cref="PermissionRole"/> for.</param>
        /// <param name="account">Account to retrieve <see cref="PermissionRole"/> for.</param>
        /// <returns>The corresponding <see cref="PermissionRole"/> for the provided <see cref="AccountRole"/>.</returns>
        public static PermissionRole? AccountPermissionRole(this AccountRole role, Account account)
        {
            PermissionRole? returnRole = null;
            switch (account.Role)
            {
                case AccountRole.Administrator:

                    returnRole = PermissionRole.Administrator;
                    break;

                case AccountRole.GroupManager:

                    returnRole = PermissionRole.GroupManager;
                    break;

                case AccountRole.HeadOfDelegation:

                    if (account.User.Nationality.IsNatoNation)
                    {
                        returnRole = PermissionRole.HeadOfDelegation;
                    }
                    else
                    {
                        returnRole = PermissionRole.LimitedHeadOfDelegation;
                    }

                    break;

                case AccountRole.User:

                    if (account.User.Status == Statuses.Industry)
                    {
                        returnRole = PermissionRole.Industry;
                    }
                    else if (account.User.Nationality.IsNatoNation)
                    {
                        returnRole = PermissionRole.User;
                    }
                    else
                    {
                        returnRole = PermissionRole.LimitedUser;
                    }

                    break;

                case AccountRole.Chairperson:

                    returnRole = PermissionRole.Chairperson;
                    break;
            }

            return returnRole;
        }

        /// <summary>
        /// Returns a boolean value as to whether the provided <see cref="AccountRole"/> is considered
        /// an additional role.
        /// </summary>
        /// <param name="accountRole">Account Role to determine whether is considered an additional role.</param>
        /// <returns>Boolean value as to whether the provided <see cref="AccountRole"/> is considered an additional role.</returns>
        public static bool IsAdditionalRole(this AccountRole accountRole)
        {
            var additionalRoles = EnumHelper
                .GetEnumsWithAttribute<AccountRole>(typeof(AdditionalRoleAttribute));
            return additionalRoles.Contains(accountRole);
        }
    }
}
