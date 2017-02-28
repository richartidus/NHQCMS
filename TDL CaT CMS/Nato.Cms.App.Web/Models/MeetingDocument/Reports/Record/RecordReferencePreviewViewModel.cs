using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Record
{
    /// <summary>
    /// View model for <see cref="RecordReference"/>s shown in a <see cref="Record"/> preview.
    /// </summary>
    public class RecordReferencePreviewViewModel : BaseReferencePreviewViewModel<RecordReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordReferencePreviewViewModel"/> class.
        /// </summary>
        /// <param name="recordReference"><see cref="RecordReference"/> to represent.</param>
        public RecordReferencePreviewViewModel(RecordReference recordReference)
            : base(recordReference)
        {
            Closed = recordReference.State == AgendaItemElementState.Closed;
        }

        /// <summary>
        /// Gets a value indicating whether the item is closed.
        /// </summary>
        public bool Closed { get; }
    }
}