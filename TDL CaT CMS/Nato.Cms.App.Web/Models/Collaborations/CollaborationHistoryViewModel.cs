using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Collaborations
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
        /// <param name="documentNumber">The number of the document.</param>
        public CollaborationHistoryViewModel(IEnumerable<CollaborationHistoryItemViewModel> collaborations, string documentNumber)
        {
            Collaborations = collaborations
                ?? throw new ArgumentNullException(nameof(collaborations), "Collaborations cannot be null.");
            DocumentNumber = documentNumber
                ?? throw new ArgumentNullException(nameof(documentNumber), "Document Number cannot be null.");
        }

        /// <summary>
        /// Gets the Collaborations within the history of the document.
        /// </summary>
        public IEnumerable<CollaborationHistoryItemViewModel> Collaborations { get; }

        /// <summary>
        /// Gets or sets the document number.
        /// </summary>
        public string DocumentNumber { get; set; }
    }
}
