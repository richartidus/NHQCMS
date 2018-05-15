using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Collaborations
{
    /// <summary>
    /// Class for acknowledging the expiration of a <see cref="DocumentCollaboration"/>.
    /// </summary>
    public class AcknowledgeCollaborationViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AcknowledgeCollaborationViewModel"/> class.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> being acknowledged.</param>
        public AcknowledgeCollaborationViewModel(DocumentCollaboration collaboration)
        {
            if (collaboration == null)
            {
                throw new ArgumentNullException(nameof(collaboration), "Collaboration cannot be null.");
            }

            ExpiryDate = collaboration.TargetEndDate;
            CollaborationId = collaboration.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AcknowledgeCollaborationViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC.</remarks>
        public AcknowledgeCollaborationViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the expiry date of the <see cref="DocumentCollaboration"/> being acknowledged.
        /// </summary>
        [Display(Name = "Expiry Date")]
        public DateTime ExpiryDate { get; set; }

        /// <summary>
        /// Gets or sets the id of the <see cref="DocumentCollaboration"/> being acknowledged.
        /// </summary>
        [Required]
        public int CollaborationId { get; set; }
    }
}