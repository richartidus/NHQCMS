using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Record
{
    /// <summary>
    /// View model for <see cref="RecordActionItem"/>s shown in a <see cref="Record"/> preview.
    /// </summary>
    public class RecordActionItemPreviewViewModel : BaseActionItemPreviewViewModel<RecordActionItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionItemPreviewViewModel"/> class.
        /// </summary>
        /// <param name="recordActionItem"><see cref="RecordActionItem"/> to represent.</param>
        public RecordActionItemPreviewViewModel(RecordActionItem recordActionItem)
            : base(recordActionItem)
        {
            Open = recordActionItem.State == AgendaItemElementState.Open;
        }

        /// <summary>
        /// Gets a value indicating whether the item is open.
        /// </summary>
        public bool Open { get; }
    }
}