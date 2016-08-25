using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Represents the state of an <see cref="RecordActionItem"/> within the context of a <see cref="Report"/>.
    /// </summary>
    public enum RecordActionItemState
    {
        /// <summary>
        /// Represents an open <see cref="RecordActionItem"/>.
        /// </summary>
        /// <remarks>
        /// Open items will be carried over to the <see cref="Agenda"/> of the next <see cref="Meeting"/> when the
        /// current one is closed.
        /// </remarks>
        Open = 1,

        /// <summary>
        /// Represents a closed <see cref="RecordActionItem"/>.
        /// </summary>
        /// <remarks>
        /// Closed items will not be carried over to the <see cref="Agenda"/> of the next <see cref="Meeting"/> when
        /// the current one is closed.
        /// </remarks>
        Closed = 2
    }
}
