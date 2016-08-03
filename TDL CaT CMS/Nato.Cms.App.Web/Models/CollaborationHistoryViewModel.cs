using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Represents a history of the <see cref="DocumentCollaboration"/>s for a <see cref="Document"/>
    /// </summary>
    public class CollaborationHistoryViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CollaborationHistoryViewModel"/> class.
        /// </summary>
        /// <param name="collaborations">Collaborations to construct view model with.</param>
        public CollaborationHistoryViewModel(IEnumerable<DocumentCollaboration> collaborations)
        {
            Collaborations = collaborations;
        }

        /// <summary>
        /// Gets the Collaborations within the history of the document.
        /// </summary>
        public IEnumerable<DocumentCollaboration> Collaborations { get; }
    }
}