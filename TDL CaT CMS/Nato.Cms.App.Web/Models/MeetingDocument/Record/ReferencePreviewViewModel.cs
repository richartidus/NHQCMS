using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Record
{
    /// <summary>
    /// View model for <see cref="RecordReference"/>s shown in a <see cref="Record"/> preview.
    /// </summary>
    public class ReferencePreviewViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReferencePreviewViewModel"/> class.
        /// </summary>
        /// <param name="reference"><see cref="RecordReference"/> to represent.</param>
        public ReferencePreviewViewModel(RecordReference reference)
        {
            Position = reference.Position;
            InitialRaising = reference.IsInitialRaising;
            Closed = reference.State == AgendaItemElementState.Closed;
            RevisionDocumentNumber = reference.Revision.DocumentNumberForRevision;
            RevisionId = reference.Revision.Id;
        }

        /// <summary>
        /// Gets the position of the item.
        /// </summary>
        public int Position { get; }

        /// <summary>
        /// Gets a value indicating whether this is the initial raising of the item.
        /// </summary>
        public bool InitialRaising { get; }

        /// <summary>
        /// Gets a value indicating whether the item is closed.
        /// </summary>
        public bool Closed { get; }

        /// <summary>
        /// Gets the document number of the revision being referenced.
        /// </summary>
        public string RevisionDocumentNumber { get; }

        /// <summary>
        /// Gets the ID of the revision being referenced.
        /// </summary>
        public int RevisionId { get; }
    }
}