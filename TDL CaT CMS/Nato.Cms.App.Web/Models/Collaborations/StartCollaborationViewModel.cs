using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Filters.Validation;
using Nato.Cms.App.Web.Models.Editors.Collaborators;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Collaborations
{
    /// <summary>
    /// View model data for start collaboration modal
    /// </summary>
    public class StartCollaborationViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StartCollaborationViewModel"/> class.
        /// </summary>
        /// <remarks>Required for model binding.</remarks>
        public StartCollaborationViewModel()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StartCollaborationViewModel"/> class.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="Document"/> that the collaboratiuon is for.</param>
        public StartCollaborationViewModel(int documentId)
        {
            DocumentId = documentId;
            Collaborators = new CollaboratorsListViewModel(documentId);
        }

        /// <summary>
        /// Gets or sets the date the <see cref="DocumentCollaboration"/> will be set to end.
        /// </summary>
        [Required]
        [Display(Name = "End Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets or sets the id of the <see cref="Document"/> the collaboration phase is for
        /// </summary>
        [Required]
        public int DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Collaborator"/> to work on a <see cref="Document"/>
        /// </summary>
        [Required]
        [EnsureMinimumElements(1, ErrorMessage = "Cannot start collaboration without collaborators." )]
        public CollaboratorsListViewModel Collaborators { get; set; }

        /// <summary>
        /// Gets or sets the custom message to send to a collaborator.
        /// </summary>
        public string Message { get; set; }
    }
}
