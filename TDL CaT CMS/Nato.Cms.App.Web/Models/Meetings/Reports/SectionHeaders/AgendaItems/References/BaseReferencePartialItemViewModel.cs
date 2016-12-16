using System;
using System.ComponentModel;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// View model for an individual <see cref="BaseReference"/> within a panel partial.
    /// </summary>
    public class BaseReferencePartialItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseReferencePartialItemViewModel"/> class.
        /// </summary>
        /// <param name="reference">Reference the view model will represent.</param>
        public BaseReferencePartialItemViewModel(BaseReference reference)
        {
            if (reference == null)
            {
                throw new ArgumentNullException(nameof(reference));
            }

            Id = reference.Id;
            Position = reference.Position;
            Group = reference.Revision.Document.Group.Name;
            Type = reference.Revision.Document.Type.Name;
            DocumentNumber = reference.Revision.DocumentNumberForRevision;
        }

        /// <summary>
        /// Gets the database ID of the reference.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the position for the reference with the parent agenda item.
        /// </summary>
        public int Position { get; private set; }

        /// <summary>
        /// Gets the group the references <see cref="Revision"/> belongs to.
        /// </summary>
        public string Group { get; private set; }

        /// <summary>
        /// Gets the type of document the references <see cref="Revision"/> is.
        /// </summary>
        public string Type { get; private set; }

        /// <summary>
        /// Gets the document number of the references <see cref="Revision"/>.
        /// </summary>
        [DisplayName("Document Number")]
        public string DocumentNumber { get; private set; }
    }
}
