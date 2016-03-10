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
        }

        /// <summary>
        /// Gets the messages that have been submitted to a collaboration.
        /// </summary>
        public IEnumerable<CollaborationMessage> Messages { get; private set; }

        /// <summary>
        /// Gets the collaboration that the model is composed of.
        /// </summary>
        public DocumentCollaboration Collaboration { get; private set; }
    }
}