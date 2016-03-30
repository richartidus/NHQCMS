using System;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Attribute to require a TDL CaT account to have the passed permission.
    /// </summary>
    public class RequireTdlCatPermissionAttribute : Attribute
    {
        /// <summary>
        /// The permission that is required by the account.
        /// </summary>
        public readonly Permission RequiredPermission;

        /// <summary>
        /// Requires a TDL CaT account to have a permission to perform the action.
        /// </summary>
        /// <param name="requiredPermission">The required permission.</param>
        public RequireTdlCatPermissionAttribute(Permission requiredPermission)
        {
            RequiredPermission = requiredPermission;
        }
    }
}
