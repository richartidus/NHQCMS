using System;
using System.ComponentModel;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.App.Web.Models.Ac322
{
    /// <summary>
    /// View model for an individual <see cref="Ac322DocumentReference"/> within a panel partial.
    /// </summary>
    public class Ac322ReferencePartialItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322ReferencePartialItemViewModel"/> class.
        /// </summary>
        /// <param name="reference">Reference the view model will represent.</param>
        public Ac322ReferencePartialItemViewModel(Ac322DocumentReference reference)
        {
            if (reference == null)
            {
                throw new ArgumentNullException(nameof(reference));
            }

            Id = reference.Id;
            Position = reference.Position;
            Group = reference.AttachedRevision.Meeting.Group.Name;
            Type = reference.AttachedRevision.Document.Type.Name;
            DocumentNumber = reference.AttachedRevision.DocumentNumberForRevision;
        }

        /// <summary>
        /// Gets the database ID of the reference.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the position for the reference within the <see cref="Ac322Document"/>.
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
