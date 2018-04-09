using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.Office.Client.Education;
using Nato.Cms.App.Web.Filters.Validation;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Collaborations
{
    /// <summary>
    /// View model for adding a <see cref="Collaborator"/>.
    /// </summary>
    public class AddCollaboratorsViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddCollaboratorsViewModel"/> class.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to construct the model with.</param>
        public AddCollaboratorsViewModel(DocumentCollaboration collaboration)
        {
            CollaborationId = collaboration.Id;
            DocumentId = collaboration.Revision.Document.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddCollaboratorsViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC.</remarks>
        public AddCollaboratorsViewModel()
        {
        }

        /// <summary>
        /// Gets or sets a list of <see cref="CollaboratorViewModel"/> entities.
        /// </summary>
        [Required]
        [EnsureMinimumElements(1, ErrorMessage = "No collaborators selected.")]
        public List<CollaboratorViewModel> Collaborators { get; set; } = new List<CollaboratorViewModel>();

        /// <summary>
        /// Gets or sets the Id of the <see cref="DocumentCollaboration"/> that the new <see cref="Collaborator"/>s are for.
        /// </summary>
        [Required]
        public int CollaborationId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Document"/> that the <see cref="DocumentCollaboration"/> is for.
        /// </summary>
        public int DocumentId { get; set; }
    }
}