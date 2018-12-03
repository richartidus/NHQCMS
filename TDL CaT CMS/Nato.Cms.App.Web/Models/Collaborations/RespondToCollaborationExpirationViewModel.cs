using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Collaborations
{
    /// <summary>
    /// View model for responding to an expiring <see cref="DocumentCollaboration"/>.
    /// </summary>
    public class RespondToCollaborationExpirationViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RespondToCollaborationExpirationViewModel"/> class.
        /// </summary>
        /// <param name="id">The Id of the collaboration that is exiring.</param>
        public RespondToCollaborationExpirationViewModel(int id)
        {
            CollaborationId = id;
        }

        /// <summary>
        /// Gets or sets the Id of the collaboration that is expiriring.
        /// </summary>
        [Required]
        public int? CollaborationId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document is checked out to a collaborator.
        /// </summary>
        public bool IsCheckedOutToCollaborator { get; set; }
    }
}