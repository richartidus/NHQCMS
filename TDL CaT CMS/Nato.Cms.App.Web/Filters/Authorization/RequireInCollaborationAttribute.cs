using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Attribute that requires a user to be in a specific <see cref="DocumentCollaboration"/>.
    /// </summary>
    public class RequireInCollaborationAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RequireInCollaborationAttribute"/> class.
        /// </summary>
        /// <param name="idProperty">The name of the property which holds the ID to resolve the <see cref="DocumentCollaboration"/> from.</param>
        public RequireInCollaborationAttribute(string idProperty)
        {
            IdProperty = idProperty;
        }

        /// <summary>
        /// Gets the name of the property which holds the ID to resolve the <see cref="DocumentCollaboration"/> from.
        /// </summary>
        public string IdProperty { get; private set; }
    }
}
