using System;
using Nato.Cms.App.Web.Filters.GroupResolver;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Attribute that requires an <see cref="Account"/> to be in a specific <see cref="Group"/>.
    /// </summary>
    public class RequireInGroupAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RequireInGroupAttribute"/> class.
        /// </summary>
        /// <param name="idProperty">The name of the property which holds the ID to resolve the group from.</param>
        /// <param name="groupIdSource">The source object to resolve the group ID from.</param>
        public RequireInGroupAttribute(string idProperty, GroupIdSource groupIdSource = GroupIdSource.GroupId)
        {
            IdProperty = idProperty;
            GroupIdSource = groupIdSource;
        }

        /// <summary>
        /// Gets the name of the property which holds the ID to resolve the group from.
        /// </summary>
        public string IdProperty { get; private set; }

        /// <summary>
        /// Gets the source object to resolve the group ID from.
        /// </summary>
        public GroupIdSource GroupIdSource { get; private set; }
    }
}
