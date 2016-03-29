using System;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Authorize attribute to require the current user be a member of the collaboration.
    /// </summary>
    public class RequireUserInCollaborationAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RequireUserInCollaborationAttribute"/> class.
        /// </summary>
        /// <param name="collaborationProperty">The name of the id property of the collaboration that the user is required to be a member of.</param>
        public RequireUserInCollaborationAttribute(string collaborationProperty)
        {
            CollaborationProperty = collaborationProperty;
        }

        /// <summary>
        /// Gets or sets the property of the collaboration id that the user is required to be a member of.
        /// </summary>
        public string CollaborationProperty { get; set; }
    }
}
