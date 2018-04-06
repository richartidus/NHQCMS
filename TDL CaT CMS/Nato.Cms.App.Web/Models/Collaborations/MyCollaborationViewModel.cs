using System.Collections.Generic;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Collaborations
{
    public class MyCollaborationViewModel
    {
        /// <summary>
        /// All the documents that the user has been included in as a Collaborator
        /// </summary>
        public List<DocumentCollaboration> DocumentsAsCollaborators { get; set; }

        /// <summary>
        /// All the documents that are currently under collaboration where the user is an Originator
        /// </summary>
        public List<DocumentCollaboration> DocumentsAsOriginators { get; set; }

        /// <summary>
        /// The current logged in users email address
        /// </summary>
        public string UsersEmail { get; set; }
    }
}
