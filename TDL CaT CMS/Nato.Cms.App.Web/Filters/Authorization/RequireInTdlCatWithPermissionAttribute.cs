using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Attribute that requires a user's <see cref="Account"/> to have a permission within TDL CaT <see cref="Group"/>.
    /// </summary>
    public class RequireInTdlCatWithPermissionAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RequireInTdlCatWithPermissionAttribute"/> class.
        /// </summary>
        /// <param name="requiredPermission">The required permission.</param>
        public RequireInTdlCatWithPermissionAttribute(Permission requiredPermission)
        {
            RequiredPermission = requiredPermission;
        }

        /// <summary>
        /// Gets the permission that is required by the account.
        /// </summary>
        public Permission RequiredPermission { get; private set; }
    }
}
