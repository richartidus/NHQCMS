using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Editors.Collaborators
{
    /// <summary>
    /// Contains information of a <see cref="Collaborator"/> for use in views.
    /// </summary>
    public class CollaboratorListViewModelItem
    {
        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> collaborating.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the Name to display for the <see cref="Collaborator"/>.
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Gets or sets the Access rights for the collaborator.
        /// </summary>
        [Display(Name = "Read/Write")]
        public CollaborationRight CollaborationRight { get; set; }
    }
}
