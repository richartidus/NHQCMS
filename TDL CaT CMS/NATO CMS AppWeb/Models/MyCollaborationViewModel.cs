using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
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