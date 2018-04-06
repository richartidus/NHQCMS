using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Collaborations
{
    /// <summary>
    /// Represents a new message to be submitted to a <see cref="DocumentCollaboration"/>.
    /// </summary>
    public class NewCollaborationMessageViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewCollaborationMessageViewModel"/> class.
        /// </summary>
        /// <param name="collaboration">Collaboration that the message will be submitted to.</param>
        public NewCollaborationMessageViewModel(DocumentCollaboration collaboration)
        {
            if (collaboration == null)
            {
                throw new ArgumentNullException(nameof(collaboration), "Collaboration cannot be null.");
            }

            CollaborationId = collaboration.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NewCollaborationMessageViewModel"/> class.
        /// </summary>
        public NewCollaborationMessageViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the collaboration that the message is to be submitted to.
        /// </summary>
        [Required]
        public int CollaborationId { get; set; }

        /// <summary>
        /// Gets or sets the content of the message to be submitted.
        /// </summary>
        [Required]
        public string Message { get; set; }
    }
}