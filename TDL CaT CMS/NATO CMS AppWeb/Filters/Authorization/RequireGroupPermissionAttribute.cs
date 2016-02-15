using System;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Attribute to require an account to have the passed permission.
    /// </summary>
    public class RequireGroupPermissionAttribute : Attribute
    {
        /// <summary>
        /// The source object to resolve the group ID from.
        /// </summary>
        public readonly GroupIdSource GroupIdSource;

        /// <summary>
        /// The name of the property which holds the ID to resolve the group from.
        /// </summary>
        public readonly string IdProperty;

        /// <summary>
        /// The permission that is required by the account.
        /// </summary>
        public readonly Permission RequiredPermission;

        /// <summary>
        /// Requires an account to have a permission to perform the action.
        /// </summary>
        /// <param name="requiredPermission">The required permission.</param>
        /// <param name="idProperty">The name of the property which holds the ID to resolve the group from.</param>
        /// <param name="groupIdSource">The type of source object to resolve the group ID from.</param>
        public RequireGroupPermissionAttribute(
            Permission requiredPermission, 
            string idProperty, 
            GroupIdSource groupIdSource = GroupIdSource.GroupId)
        {
            RequiredPermission = requiredPermission;
            IdProperty = idProperty;
            GroupIdSource = groupIdSource;
        }
    }
}
