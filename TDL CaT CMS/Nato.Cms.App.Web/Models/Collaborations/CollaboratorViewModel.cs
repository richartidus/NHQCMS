using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Collaborations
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
        [Display(Name = "Read/Write")]
        public CollaborationRight CollaborationRight { get; set; }
    }
}
