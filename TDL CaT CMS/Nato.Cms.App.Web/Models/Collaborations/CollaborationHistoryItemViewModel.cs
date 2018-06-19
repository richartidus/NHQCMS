using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Collaborations
{
    /// <summary>
    /// View model for collaboration history items.
    /// </summary>
    public class CollaborationHistoryItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CollaborationHistoryItemViewModel"/> class.
        /// </summary>
        /// <param name="collaboration">The collaboration to set.</param>
        public CollaborationHistoryItemViewModel(DocumentCollaboration collaboration)
        {
            Collaboration = collaboration
                ?? throw new ArgumentNullException($"{nameof(collaboration)} cannot be null.");
        }

        /// <summary>
        /// Gets or sets a value indicating whether the current <see cref="User"/> can view the collaboration history.
        /// </summary>
        public bool CanViewCollaborationHistory { get; set; }

        /// <summary>
        /// Gets or sets the document collaboration in context of the collaboration history.
        /// </summary>
        public DocumentCollaboration Collaboration { get; set; }
    }
}