using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Contains information of a collaborator for use in views.
    /// </summary>
    public class CollaboratorViewModel
    {
        /// <summary>
        /// Id of the user collaborating
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Name to display for the collaborator
        /// </summary>
        public string DisplayName { get; set; }
        /// <summary>
        /// Access rights for the collaborator
        /// </summary>
        public CollaborationRight CollaborationRight { get; set; }

    
    }
}