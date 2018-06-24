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
            if (collaboration == null)
            {
                throw new ArgumentNullException(nameof(collaboration), $"{nameof(collaboration)} cannot be null.");
            }

            CollaborationId = collaboration.Id;
            StartDate = collaboration.StartDate;
            EndDate = collaboration.EndDate;
            DisplayName = collaboration.OriginatorUser.DisplayName;
        }

        /// <summary>
        /// Gets or sets the Id of the collaboration.
        /// </summary>
        public int CollaborationId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current <see cref="User"/> can view the collaboration history.
        /// </summary>
        public bool CanViewCollaborationHistory { get; set; }

        /// <summary>
        /// Gets or sets the display name of the originator.
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Gets or sets the start date of the collaboration.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date of the collaboration.
        /// </summary>
        public DateTime? EndDate { get; set; }
    }
}