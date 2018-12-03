using System.Collections.Generic;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Collaborations
{
    /// <summary>
    /// View model for the collaboration panels.
    /// </summary>
    public class MyCollaborationViewModel
    {
        /// <summary>
        /// Gets or sets all the documents that the user has been included in as a Collaborator.
        /// </summary>
        public List<DocumentCollaboration> DocumentsAsCollaborators { get; set; }

        /// <summary>
        /// Gets or sets all the documents that are currently under collaboration where the user is an Originator.
        /// </summary>
        public List<DocumentCollaboration> DocumentsAsOriginators { get; set; }

        /// <summary>
        /// Gets or sets the current logged in users email address.
        /// </summary>
        public string UsersEmail { get; set; }

        /// <summary>
        /// Gets or sets the name of the group that the collaborations are part of.
        /// </summary>
        public string GroupName { get; set; }
    }
}
