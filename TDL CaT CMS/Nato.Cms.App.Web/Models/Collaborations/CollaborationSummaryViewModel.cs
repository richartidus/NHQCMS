using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Collaborations
{
    /// <summary>
    /// A summary model for a <see cref="DocumentCollaboration"/>.
    /// </summary>
    public class CollaborationSummaryViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CollaborationSummaryViewModel"/> class.
        /// </summary>
        /// <param name="collaboration">Collaboration to construct the view model with.</param>
        public CollaborationSummaryViewModel(DocumentCollaboration collaboration)
        {
            if (collaboration == null)
            {
                throw new ArgumentNullException(nameof(collaboration), "Collaboration cannot be null.");
            }

            Messages = collaboration.CollaborationMessages.OrderByDescending(message => message.TimeSubmitted);
            CollaborationId = collaboration.Id;
        }

        /// <summary>
        /// Gets or sets the messages that have been submitted to a collaboration.
        /// </summary>
        public IEnumerable<CollaborationMessage> Messages { get; set; }

        /// <summary>
        /// Gets or sets the Id for the <see cref="DocumentCollaboration"/>.
        /// </summary>
        public int CollaborationId { get; set; }
    }
}