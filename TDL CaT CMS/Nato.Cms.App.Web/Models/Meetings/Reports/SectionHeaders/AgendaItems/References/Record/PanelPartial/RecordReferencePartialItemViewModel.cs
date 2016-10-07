using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.PanelPartial
{
    /// <summary>
    /// View model for an individual <see cref="RecordReference"/> within a <see cref="RecordReferencePartialViewModel"/>.
    /// </summary>
    public class RecordReferencePartialItemViewModel : BaseReferencePartialItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordReferencePartialItemViewModel"/> class.
        /// </summary>
        /// <param name="recordReference">Domain model to be represented.</param>
        public RecordReferencePartialItemViewModel(RecordReference recordReference)
            : base(recordReference)
        {
            State = recordReference.State;
        }

        /// <summary>
        /// Gets the current state of the item.
        /// </summary>
        public AgendaItemElementState State { get; private set; }
    }
}