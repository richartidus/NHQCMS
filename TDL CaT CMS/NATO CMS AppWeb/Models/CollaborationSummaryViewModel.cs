using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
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
            Messages = collaboration.CollaborationMessages.OrderByDescending(message => message.TimeSubmitted);
            Collaboration = collaboration;
            NewMessageViewModel = new NewCollaborationMessageViewModel(collaboration);
        }

        /// <summary>
        /// Gets or sets the messages that have been submitted to a collaboration.
        /// </summary>
        public IEnumerable<CollaborationMessage> Messages { get; set; }

        /// <summary>
        /// Gets or sets the view model for submitting a new message for the collaboration.
        /// </summary>
        public NewCollaborationMessageViewModel NewMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the collaboration that the model is composed of.
        /// </summary>
        public DocumentCollaboration Collaboration { get; set; }
    }
}