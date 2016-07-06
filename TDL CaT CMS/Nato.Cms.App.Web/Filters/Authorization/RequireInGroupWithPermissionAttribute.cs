using System;
using Nato.Cms.App.Web.Filters.GroupResolver;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Attribute that requires an <see cref="Account"/> to have a <see cref="Permission"/> within a <see cref="Group"/>.
    /// </summary>
    public class RequireInGroupWithPermissionAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RequireInGroupWithPermissionAttribute"/> class.
        /// </summary>
        /// <param name="requiredPermission">The required <see cref="Permission"/>.</param>
        /// <param name="idProperty">The name of the property which holds the ID to resolve the <see cref="Group"/> from.</param>
        /// <param name="groupIdSource">The type of source object to resolve the <see cref="Group"/> ID from.</param>
        public RequireInGroupWithPermissionAttribute(
            Permission requiredPermission,
            string idProperty,
            GroupIdSource groupIdSource = GroupIdSource.GroupId)
        {
            RequiredPermission = requiredPermission;
            IdProperty = idProperty;
            GroupIdSource = groupIdSource;
        }

        /// <summary>
        /// Gets the <see cref="Permission"/> that is required by the <see cref="Account"/>.
        /// </summary>
        public Permission RequiredPermission { get; private set; }

        /// <summary>
        /// Gets the name of the property which holds the ID to resolve the <see cref="Group"/> from.
        /// </summary>
        public string IdProperty { get; private set; }

        /// <summary>
        /// Gets the source object to resolve the <see cref="Group"/> ID from.
        /// </summary>
        public GroupIdSource GroupIdSource { get; private set; }
    }
}
