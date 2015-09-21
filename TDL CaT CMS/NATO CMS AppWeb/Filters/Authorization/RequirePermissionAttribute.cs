using System;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Attribute to require an account to have the passed permission.
    /// </summary>
    public class RequirePermissionAttribute : Attribute
    {
        /// <summary>
        /// The permission that is required by the account.
        /// </summary>
        public readonly Permission RequiredPermission;

        /// <summary>
        /// Requires an account to have a permission to perform the action.
        /// </summary>
        /// <param name="requiredPermission">The required permission.</param>
        public RequirePermissionAttribute(Permission requiredPermission)
        {
            RequiredPermission = requiredPermission;
        }
    }
}
