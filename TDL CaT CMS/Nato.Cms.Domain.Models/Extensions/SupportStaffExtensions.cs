using System.Linq;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.Exceptions;

namespace Nato.Cms.Models.Domain.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="SupportStaff"/>.
    /// </summary>
    public static class SupportStaffExtensions
    {
        /// <summary>
        /// Checks whether the support staff has an active Group Manager.
        /// </summary>
        /// <param name="supportStaff">Support staff to check for managers in.</param>
        /// <returns>True if there is an active manager, false otherwise.</returns>
        /// <exception cref="MissingGroupException">
        /// Thrown if the support staff does not have an associated <see cref="Group"/>.
        /// </exception>
        public static bool HasManager(this SupportStaff supportStaff)
        {
            if (supportStaff.Group == null)
            {
                throw new MissingGroupException();
            }

            return supportStaff.Group.Accounts.Any(account =>
                account.User.AssociatedBody != null
                && account.User.AssociatedBody.Equals(supportStaff)
                && account.Status == Account.AccountStatus.Activated
                && account.Role == Role.GroupManager);
        }
    }
}
