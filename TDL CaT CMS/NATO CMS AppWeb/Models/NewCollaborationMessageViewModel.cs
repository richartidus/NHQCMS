using Nato.Cms.Models.Domain;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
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
            Collaboration = collaboration;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NewCollaborationMessageViewModel"/> class.
        /// </summary>
        public NewCollaborationMessageViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the collaboration that the message is to be submitted to.
        /// </summary>
        [Required]
        public DocumentCollaboration Collaboration { get; set; }

        /// <summary>
        /// Gets or sets the content of the message to be submitted.
        /// </summary>
        [Required]
        public string Message { get; set; }
    }
}