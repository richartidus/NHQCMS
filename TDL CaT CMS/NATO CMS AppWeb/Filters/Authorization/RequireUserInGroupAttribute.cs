using System;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    public class RequireUserInGroupAttribute : Attribute
    {
        /// <summary>
        /// The name of the property which holds the ID to resolve the group from.
        /// </summary>
        public readonly string IdProperty;

        /// <summary>
        /// The source object to resolve the group ID from.
        /// </summary>
        public readonly GroupIdSource GroupIdSource;

        /// <summary>
        /// The required role, if any.
        /// </summary>
        public readonly Role RequiredRole;

        public RequireUserInGroupAttribute(string idProperty, GroupIdSource groupIdSource = GroupIdSource.GroupId,
            Role requiredRole = Role.None)
        {
            IdProperty = idProperty;
            GroupIdSource = groupIdSource;
            RequiredRole = requiredRole;
        }
    }
}